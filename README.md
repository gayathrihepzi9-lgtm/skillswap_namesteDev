# SkillSwap – Community Skill Exchange

SkillSwap is a simple demo app for matching people who want to teach and learn skills. Judges can sign in with demo accounts, create a profile, search for matches, and send exchange requests.

## Demo accounts
Use any of these accounts to sign in:

- demo@skillswap.dev
- aisha@skillswap.dev
- daniel@skillswap.dev
- mina@skillswap.dev
- sara@skillswap.dev
- omar@skillswap.dev

Password for all demo accounts:

- Pass123$

## What judges can test
- Create or update a profile
- Add skills to the profile
- Search for people by skill
- Send an exchange request
- Sign in with another demo account to view the request

## Run locally
### 1) Start the backend
Open a terminal in the backend folder:

```bash
cd backend/CommunitySkillExchange.Api
dotnet run
```

The API will run at:
- http://localhost:61646
- https://localhost:61645

### 2) Start the frontend
Open a second terminal in the frontend folder:

```bash
cd frontend/community-skill-exchange
npm install
npm run dev
```

The frontend will open at:
- http://localhost:5173

## Suggested judge flow
1. Open the frontend in the browser.
2. Click a demo account button on the login page.
3. Create your profile and add skills.
4. Go to Discover and search for people.
5. Send an exchange request.
6. Sign out and sign in with another demo account to see the request appear in Requests.

## Notes
- This demo uses a simple JWT-based authentication flow for easy judging.
- The app uses a local SQL Server connection configured for development.
- The backend and frontend are already wired together for the demo experience.
