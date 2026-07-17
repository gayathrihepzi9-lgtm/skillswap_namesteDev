# Testing and Deployment Plan

## How to test the app locally

### Backend
1. Open the backend project folder.
2. Run the API locally.
3. Open Swagger at the local URL.
4. Test the following flows:
   - Create user
   - Get user by id
   - Update user
   - Add skill to user
   - Remove skill from user

### Frontend
1. Install frontend dependencies.
2. Start the Vite dev server.
3. Open the app in the browser.
4. Verify the profile page loads and can submit a profile.

## Data persistence approach

### Recommended for hackathon/demo
Use a real relational database instead of in-memory storage.

Best option:
- Backend: Azure App Service
- Frontend: Azure Static Web Apps or Vercel/Netlify
- Database: Azure SQL Database

Why this is best:
- persistence survives restarts,
- judges can verify real data,
- it is easier to demonstrate than local-only storage.

## Database strategy
- Use SQL Server with EF Core.
- Keep the database schema managed with EF Core migrations.
- Use seed SQL scripts for dummy users and skills.
- Store the connection string in environment variables in production.

## Seed data
Use the SQL script at [scripts/seed-data.sql](../scripts/seed-data.sql) to create sample users and skills for demo purposes.
