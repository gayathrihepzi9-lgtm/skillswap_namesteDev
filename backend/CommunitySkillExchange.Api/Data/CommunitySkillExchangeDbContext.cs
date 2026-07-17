using CommunitySkillExchange.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CommunitySkillExchange.Api.Data;

public class CommunitySkillExchangeDbContext : DbContext
{
    public CommunitySkillExchangeDbContext(DbContextOptions<CommunitySkillExchangeDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<UserSkill> UserSkills => Set<UserSkill>();
    public DbSet<ExchangeSession> ExchangeSessions => Set<ExchangeSession>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserSkill>()
            .HasOne(us => us.User)
            .WithMany(u => u.UserSkills)
            .HasForeignKey(us => us.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserSkill>()
            .HasOne(us => us.Skill)
            .WithMany(s => s.UserSkills)
            .HasForeignKey(us => us.SkillId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ExchangeSession>()
            .HasOne(es => es.Requester)
            .WithMany()
            .HasForeignKey(es => es.RequesterId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ExchangeSession>()
            .HasOne(es => es.Receiver)
            .WithMany()
            .HasForeignKey(es => es.ReceiverId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ExchangeSession>()
            .HasOne(es => es.RequestedSkill)
            .WithMany()
            .HasForeignKey(es => es.RequestedSkillId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ExchangeSession>()
            .HasOne(es => es.OfferedSkill)
            .WithMany()
            .HasForeignKey(es => es.OfferedSkillId)
            .OnDelete(DeleteBehavior.Restrict);

        base.OnModelCreating(modelBuilder);
    }
}
