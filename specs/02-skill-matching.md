# Feature Spec 02: Skill Matching

## Summary
Provide a simple matching experience that suggests people who can teach the skills a user wants to learn.

## Goals
- Help users discover compatible peers quickly
- Keep matching logic simple and transparent
- Support the MVP demo with meaningful recommendations

## Scope
Included in MVP:
- Match suggestions based on teach/learn preferences
- Basic result ordering by relevance

Out of scope for MVP:
- Complex recommendation engine
- AI-based ranking
- Geolocation or live availability

## Functional Requirements
1. A user can view suggested matches.
2. Matching is based on overlap between one user’s learn skills and another user’s teach skills.
3. Each match shows the shared skill context clearly.
4. A user can click into a match to view profile details.

## Backend API
- GET /api/matches?userId={id}
- GET /api/matches/{userId}/suggestions

## Data Model
### MatchResult (DTO, not persisted)
- UserId
- Name
- MatchScore
- TeachSkills
- LearnSkills

### Existing Entities Used
- User
- UserSkill

## Frontend UI
- DiscoverPage
- MatchList
- MatchCard
- FilterPanel

## Acceptance Criteria
- A user sees matches for skills they want to learn.
- Matches are displayed with clear reasons and skill names.
- The API returns suggestions in a consistent JSON structure.

## Example User Story
As a learner, I want to see other users who can teach me the skills I need so that I can connect with them easily.
