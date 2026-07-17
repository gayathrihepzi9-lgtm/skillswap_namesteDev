# Community Skill Exchange - Overall Plan

## Project Goal
Build a hackathon-friendly MVP for a community-driven knowledge exchange platform where users can share skills, discover others with complementary interests, and request skill exchange sessions.

## Tech Stack
- Backend: .NET 6 ASP.NET Core Web API
- Database: SQL Server with Entity Framework Core
- Frontend: React with functional components and modern hooks

## MVP Scope
The prototype will focus on three core features:
1. User profile creation and skill listing
2. Skill matching engine
3. Simple request/accept exchange workflow

## Proposed Architecture
### Backend
- ASP.NET Core Web API with controllers
- Service layer for business logic
- DTOs for API contracts
- EF Core for persistence
- SQL Server for relational data storage

### Frontend
- React app with routing
- Functional components and hooks
- Simple state management for MVP
- Pages for profile, discovery, and requests

## Feature Breakdown
### 1. User Profile and Skill Listing
- Users can create and edit profiles
- Users can list skills they can teach and skills they want to learn
- Skills are stored with a preference type

### 2. Skill Matching
- The system suggests other users who teach skills the current user wants to learn
- Matches are shown with basic relevance information

### 3. Exchange Session Workflow
- Users can request a skill exchange session
- Receivers can accept or decline requests
- Session status is tracked through the lifecycle

## Data Model Summary
- Users
- Skills
- UserSkills
- ExchangeSessions

## Implementation Order
1. Create backend project structure
2. Set up SQL Server + EF Core models and migrations
3. Implement user and skill endpoints
4. Implement match suggestions
5. Implement exchange request workflow
6. Build React UI for profile, discovery, and requests
7. Seed sample data and test the end-to-end flow

## Prototype Success Criteria
- Users can create profiles and add skills
- The app can suggest potential matches
- Users can request and manage exchange sessions
- The demo can be presented clearly within a hackathon timeline

## Future Enhancements
- Authentication and authorization
- Messaging and scheduling
- Ratings and reputation
- Advanced search and filtering
