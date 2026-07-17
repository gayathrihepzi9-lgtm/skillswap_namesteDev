# Database deployment

Use [database-schema.sql](../scripts/database-schema.sql) to create the Community Skill Exchange schema in a target SQL Server or Azure SQL database. The script is idempotent: it creates missing tables, keys, and indexes and leaves existing tables/data untouched.

For a deployment pipeline, run the PowerShell wrapper. It requires the `SqlServer` PowerShell module because it uses `Invoke-Sqlcmd`.

```powershell
./scripts/deploy-database.ps1 -ConnectionString $env:COMMUNITY_SKILL_EXCHANGE_CONNECTION_STRING
```

To create the schema and load the hackathon demo records:

```powershell
./scripts/deploy-database.ps1 -ConnectionString $env:COMMUNITY_SKILL_EXCHANGE_CONNECTION_STRING -IncludeSeedData
```

Keep the connection string in the pipeline's secret store. Do not commit a production connection string to the repository.
