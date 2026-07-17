# Community Skill Exchange - Project Resume Prompt

## Project Overview
Building a hackathon MVP platform where users can exchange skills. Stack: .NET 6 ASP.NET Core Web API, SQL Server + EF Core, React with Vite.

## What Has Been Completed

### Phase 1: User Profile and Skill Listing ✅
**Status: TESTED AND WORKING**

Backend:
- User entity with Name, Bio, Email, AvatarUrl, CreatedAt
- Skill entity with Name, Category
- UserSkill junction table with PreferenceType (Teach/Learn), ProficiencyLevel
- UserService with CRUD operations
- UsersController with endpoints:
  - POST /api/users
  - GET /api/users/{id}
  - PUT /api/users/{id}
  - POST /api/users/{id}/skills
  - DELETE /api/users/{id}/skills/{skillId}
- EF Core DbContext with migrations (LocalDB)
- CORS enabled for frontend communication

Frontend:
- ProfilePage with form to create/edit user profile
- Skill management UI
- Integration with backend API
- Successfully saves data to database

Database:
- LocalDB (localdb)\MSSQLLocalDB
- Database name: CommunitySkillExchange
- Tables: Users, Skills, UserSkills
- Seed data includes 3 sample users with skills

### Phase 2: Skill Matching ✅
**Status: IMPLEMENTED AND READY TO TEST**

Backend:
- MatchService with matching algorithm
- Algorithm: Scores users by skills they can teach that match what you want to learn (10 points each) + skills they want to learn that match what you teach (5 points each)
- MatchesController with endpoint:
  - GET /api/matches?userId={id}
- Returns list of MatchResultDto sorted by match score

Frontend:
- DiscoverPage shows matched users
- Displays user info, match score, and skills context
- Can enter userId and search for matches

### Phase 3: Exchange Session Workflow ✅
**Status: FULLY IMPLEMENTED, NOT YET TESTED**

Backend:
- ExchangeSession entity with RequesterId, ReceiverId, RequestedSkillId, OfferedSkillId, Status, Notes, timestamps
- ExchangeService with full CRUD:
  - CreateExchangeAsync
  - GetExchangesForUserAsync
  - GetExchangeByIdAsync
  - AcceptExchangeAsync
  - DeclineExchangeAsync
- ExchangesController with endpoints:
  - POST /api/exchanges?userId={id}
  - GET /api/exchanges?userId={id}
  - PATCH /api/exchanges/{id}/accept
  - PATCH /api/exchanges/{id}/decline
- DbContext relationships configured with proper foreign keys

Frontend:
- DiscoverPage enhanced with modal to request exchanges
- RequestsPage to view and manage exchange requests
- Accept/Decline buttons for incoming requests
- Shows incoming vs outgoing requests clearly

## Current Project State

### Backend
- Running on: http://localhost:61646 and https://localhost:61645
- All three phases implemented and compiled without errors
- Swagger enabled at /swagger/index.html
- CORS configured for http://localhost:3000
- Database: LocalDB with seed data

### Frontend
- Running on: http://localhost:3000
- All pages built: Profile, Discover, Requests
- React Router configured
- API calls to correct backend URL

### Project Structure
```
Project/
├── backend/
│   └── CommunitySkillExchange.Api/
│       ├── Models/ (User, Skill, UserSkill, ExchangeSession)
│       ├── Services/ (UserService, MatchService, ExchangeService)
│       ├── Controllers/ (UsersController, MatchesController, ExchangesController)
│       ├── Data/ (DbContext)
│       ├── Program.cs (with CORS, DI registration)
│       └── appsettings.json (LocalDB connection)
├── frontend/
│   └── community-skill-exchange/
│       ├── src/
│       │   ├── pages/ (ProfilePage, DiscoverPage, RequestsPage)
│       │   ├── App.jsx (routing)
│       │   └── main.jsx
│       └── package.json (React, Vite, React Router)
├── specs/ (feature specs for each phase)
├── scripts/ (seed-data.sql)
├── docs/ (testing and deployment guides)
└── .codex/ (senior-developer-guidance.md)
```

## What Still Needs to Be Done

### Testing
- [ ] Phase 2: Test matching algorithm in Swagger and verify results
- [ ] Phase 3: Test complete exchange flow (create, accept, decline)
- [ ] End-to-end: Test all three features working together

### Enhancements (Post-MVP)
- Authentication and authorization
- User ratings and reputation
- Messaging and scheduling
- Advanced search filtering
- Profile photo uploads

## How to Resume Development

### 1. Start the Backend
```bash
cd f:\FAANG2025\2025_learnPath\Project\backend\CommunitySkillExchange.Api
dotnet run
```
Backend will be available at:
- Swagger: http://localhost:61646/swagger/index.html
- API: http://localhost:61646

### 2. Start the Frontend
```bash
cd f:\FAANG2025\2025_learnPath\Project\frontend\community-skill-exchange
npm run dev
```
Frontend will be available at: http://localhost:3000

### 3. Next Testing Steps
1. Create a user in the Profile page
2. Add skills (mark some as Teach, some as Learn)
3. Go to Discover to see skill matches
4. Click "Request Exchange" on a match
5. Go to Requests to manage the exchange request
6. Accept or decline

### 4. Database & Data
- Database: (localdb)\MSSQLLocalDB
- Database name: CommunitySkillExchange
- View data with Azure Data Studio or SSMS
- Seed data includes 3 sample users if database is empty

## Key Files to Know

### Backend
- Program.cs: Startup configuration, CORS, DI
- DbContext: Data/CommunitySkillExchangeDbContext.cs
- Services: Services/UserService.cs, MatchService.cs, ExchangeService.cs
- Controllers: Controllers/UsersController.cs, MatchesController.cs, ExchangesController.cs

### Frontend
- App.jsx: Routing and navigation
- src/pages/ProfilePage.jsx: User profile creation
- src/pages/DiscoverPage.jsx: Matching and exchange requests
- src/pages/RequestsPage.jsx: Manage exchange requests

## Important Notes
- CORS is configured to allow http://localhost:3000
- Frontend calls http://localhost:61646 for all API requests
- Database uses LocalDB for quick local development
- All features follow SOLID principles and clean code patterns (see .codex/senior-developer-guidance.md)

## To Deploy for Judges
- Use Azure App Service for backend
- Use Azure Static Web Apps or Vercel for frontend
- Use Azure SQL Database for data persistence
- Update appsettings.Production.json with cloud connection string
- Run seed-data.sql on production database to populate demo data

## Checklist for Next Session
- [ ] Start backend
- [ ] Start frontend
- [ ] Test Phase 2 matching in Swagger
- [ ] Test Phase 3 exchange workflow end-to-end
- [ ] Mark completed items in specs/implementation-checklist.md
- [ ] Prepare demo scenario for judges
