-- Community Skill Exchange database schema
-- Safe to run repeatedly against an existing SQL Server or Azure SQL database.

IF OBJECT_ID(N'[dbo].[Users]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Users]
    (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(max) NOT NULL,
        [Bio] nvarchar(max) NOT NULL,
        [Email] nvarchar(max) NOT NULL,
        [AvatarUrl] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
    );
END;
GO

IF OBJECT_ID(N'[dbo].[Skills]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Skills]
    (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(max) NOT NULL,
        [Category] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Skills] PRIMARY KEY ([Id])
    );
END;
GO

IF OBJECT_ID(N'[dbo].[UserSkills]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[UserSkills]
    (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [SkillId] int NOT NULL,
        [PreferenceType] nvarchar(max) NOT NULL,
        [ProficiencyLevel] nvarchar(max) NULL,
        CONSTRAINT [PK_UserSkills] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserSkills_Users_UserId]
            FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_UserSkills_Skills_SkillId]
            FOREIGN KEY ([SkillId]) REFERENCES [dbo].[Skills] ([Id]) ON DELETE NO ACTION
    );

    CREATE INDEX [IX_UserSkills_UserId] ON [dbo].[UserSkills] ([UserId]);
    CREATE INDEX [IX_UserSkills_SkillId] ON [dbo].[UserSkills] ([SkillId]);
END;
GO

IF OBJECT_ID(N'[dbo].[ExchangeSessions]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ExchangeSessions]
    (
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
END;
GO
