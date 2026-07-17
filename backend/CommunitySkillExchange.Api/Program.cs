using System.Text;
using CommunitySkillExchange.Api.Data;
using CommunitySkillExchange.Api.Models;
using CommunitySkillExchange.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var jwtKey = builder.Configuration["Jwt:Key"] ?? "development-jwt-signing-key-please-change";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "CommunitySkillExchange",
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "CommunitySkillExchange.Api",
            ValidateLifetime = true
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    var frontend = builder.Configuration["FrontendUrl"];
    var origins = (frontend ?? "http://localhost:3000,http://localhost:5173").Split(',', StringSplitOptions.RemoveEmptyEntries);
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(origins)
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddDbContext<CommunitySkillExchangeDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IMatchService, MatchService>();
builder.Services.AddScoped<IExchangeService, ExchangeService>();

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { success = false, message = "An unexpected error occurred." });
    });
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<CommunitySkillExchangeDbContext>();
    dbContext.Database.EnsureCreated();

    // EnsureCreated only creates a brand-new database. Existing LocalDB databases
    // created before the exchange workflow need this table added separately.
    dbContext.Database.ExecuteSqlRaw(@"
        IF OBJECT_ID(N'[dbo].[ExchangeSessions]', N'U') IS NULL
        BEGIN
            CREATE TABLE [dbo].[ExchangeSessions] (
                [Id] int NOT NULL IDENTITY,
                [RequesterId] int NOT NULL,
                [ReceiverId] int NOT NULL,
                [RequestedSkillId] int NOT NULL,
                [OfferedSkillId] int NOT NULL,
                [Status] nvarchar(max) NOT NULL,
                [Notes] nvarchar(max) NULL,
                [RequestedAt] datetime2 NOT NULL,
                [AcceptedAt] datetime2 NULL,
                CONSTRAINT [PK_ExchangeSessions] PRIMARY KEY ([Id]),
                CONSTRAINT [FK_ExchangeSessions_Users_RequesterId]
                    FOREIGN KEY ([RequesterId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE NO ACTION,
                CONSTRAINT [FK_ExchangeSessions_Users_ReceiverId]
                    FOREIGN KEY ([ReceiverId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE NO ACTION,
                CONSTRAINT [FK_ExchangeSessions_Skills_RequestedSkillId]
                    FOREIGN KEY ([RequestedSkillId]) REFERENCES [dbo].[Skills] ([Id]) ON DELETE NO ACTION,
                CONSTRAINT [FK_ExchangeSessions_Skills_OfferedSkillId]
                    FOREIGN KEY ([OfferedSkillId]) REFERENCES [dbo].[Skills] ([Id]) ON DELETE NO ACTION
            );

            CREATE INDEX [IX_ExchangeSessions_RequesterId] ON [dbo].[ExchangeSessions] ([RequesterId]);
            CREATE INDEX [IX_ExchangeSessions_ReceiverId] ON [dbo].[ExchangeSessions] ([ReceiverId]);
            CREATE INDEX [IX_ExchangeSessions_RequestedSkillId] ON [dbo].[ExchangeSessions] ([RequestedSkillId]);
            CREATE INDEX [IX_ExchangeSessions_OfferedSkillId] ON [dbo].[ExchangeSessions] ([OfferedSkillId]);
        END");

    if (!dbContext.Skills.Any())
    {
        dbContext.Skills.AddRange(
            new Skill { Name = "C#", Category = "Programming" },
            new Skill { Name = "React", Category = "Frontend" },
            new Skill { Name = "SQL Server", Category = "Database" },
            new Skill { Name = "Docker", Category = "DevOps" });

        dbContext.SaveChanges();
    }
}

app.Run();
