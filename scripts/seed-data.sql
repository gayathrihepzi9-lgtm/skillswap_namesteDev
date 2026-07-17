-- Seed data for Community Skill Exchange MVP
-- Run this after the database is created.

IF NOT EXISTS (SELECT 1 FROM dbo.Skills)
BEGIN
    INSERT INTO dbo.Skills (Name, Category)
    VALUES
        ('C#', 'Programming'),
        ('React', 'Frontend'),
        ('SQL Server', 'Database'),
        ('Docker', 'DevOps');
END

IF NOT EXISTS (SELECT 1 FROM dbo.Users)
BEGIN
    INSERT INTO dbo.Users (Name, Bio, Email, AvatarUrl, CreatedAt)
    VALUES
        ('Aisha Khan', 'Frontend developer interested in modern UI patterns.', 'aisha@example.com', 'https://example.com/aisha.png', GETUTCDATE()),
        ('Daniel Brooks', 'Backend engineer focused on APIs and cloud services.', 'daniel@example.com', 'https://example.com/daniel.png', GETUTCDATE()),
        ('Mina Patel', 'Product-minded engineer who loves dev tooling and automation.', 'mina@example.com', 'https://example.com/mina.png', GETUTCDATE());
END

IF NOT EXISTS (SELECT 1 FROM dbo.UserSkills)
BEGIN
    DECLARE @AishaId INT = (SELECT TOP 1 Id FROM dbo.Users WHERE Email = 'aisha@example.com');
    DECLARE @DanielId INT = (SELECT TOP 1 Id FROM dbo.Users WHERE Email = 'daniel@example.com');
    DECLARE @MinaId INT = (SELECT TOP 1 Id FROM dbo.Users WHERE Email = 'mina@example.com');

    DECLARE @ReactId INT = (SELECT TOP 1 Id FROM dbo.Skills WHERE Name = 'React');
    DECLARE @CSharpId INT = (SELECT TOP 1 Id FROM dbo.Skills WHERE Name = 'C#');
    DECLARE @SqlId INT = (SELECT TOP 1 Id FROM dbo.Skills WHERE Name = 'SQL Server');
    DECLARE @DockerId INT = (SELECT TOP 1 Id FROM dbo.Skills WHERE Name = 'Docker');

    INSERT INTO dbo.UserSkills (UserId, SkillId, PreferenceType, ProficiencyLevel)
    VALUES
        (@AishaId, @ReactId, 'Teach', 'Intermediate'),
        (@AishaId, @CSharpId, 'Learn', 'Beginner'),
        (@DanielId, @CSharpId, 'Teach', 'Advanced'),
        (@DanielId, @DockerId, 'Learn', 'Intermediate'),
        (@MinaId, @SqlId, 'Teach', 'Intermediate'),
        (@MinaId, @ReactId, 'Learn', 'Beginner');
END

IF NOT EXISTS (SELECT 1 FROM dbo.ExchangeSessions)
BEGIN
    DECLARE @AishaId INT = (SELECT TOP 1 Id FROM dbo.Users WHERE Email = 'aisha@example.com');
    DECLARE @DanielId INT = (SELECT TOP 1 Id FROM dbo.Users WHERE Email = 'daniel@example.com');
    DECLARE @MinaId INT = (SELECT TOP 1 Id FROM dbo.Users WHERE Email = 'mina@example.com');

    DECLARE @ReactId INT = (SELECT TOP 1 Id FROM dbo.Skills WHERE Name = 'React');
    DECLARE @CSharpId INT = (SELECT TOP 1 Id FROM dbo.Skills WHERE Name = 'C#');
    DECLARE @SqlId INT = (SELECT TOP 1 Id FROM dbo.Skills WHERE Name = 'SQL Server');

    INSERT INTO dbo.ExchangeSessions (RequesterId, ReceiverId, RequestedSkillId, OfferedSkillId, Status, Notes, RequestedAt, AcceptedAt)
    VALUES
        (@AishaId, @DanielId, @CSharpId, @ReactId, 'Pending', 'Interested in learning C# from Daniel!', GETUTCDATE(), NULL),
        (@MinaId, @AishaId, @ReactId, @SqlId, 'Accepted', 'Excited to learn React!', DATEADD(HOUR, -2, GETUTCDATE()), GETUTCDATE()),
        (@DanielId, @MinaId, @SqlId, @CSharpId, 'Declined', 'Not available this month', DATEADD(DAY, -1, GETUTCDATE()), NULL);
END

