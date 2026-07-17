# Feature Spec 04: Frontend Architecture and UI

## Summary
Define the React frontend structure and user experience for the Community Skill Exchange MVP.

## Goals
- Provide a clear frontend blueprint for implementation
- Keep the UI simple and hackathon-friendly
- Support the three core features: profile, matching, and exchanges

## Scope
Included in MVP:
- App shell and navigation
- Profile page
- Discover/matches page
- Requests/sessions page
- Reusable UI components

Out of scope for MVP:
- Authentication system
- Complex state management libraries
- Advanced styling frameworks

## Functional Requirements
1. The app should have a simple navigation bar with links to main sections.
2. The app should render a profile page where users can create and edit their skills.
3. The app should render a discover page showing suggested matches.
4. The app should render a requests page showing incoming and outgoing exchange requests.
5. The app should use functional React components and hooks.

## Suggested Pages
- HomePage
- ProfilePage
- DiscoverPage
- RequestsPage
- SessionsPage

## Suggested Components
- Navbar
- Layout
- Card
- Button
- Modal
- FormField
- SkillBadge
- MatchCard
- ExchangeRequestModal

## State and Data Flow
- Use React hooks such as useState, useEffect, and useMemo.
- Use a simple API service layer to call the backend.
- Keep state local where possible for MVP.

## API Integration Expectations
The frontend should call the following backend endpoints:
- POST /api/users
- GET /api/users/{id}
- POST /api/users/{id}/skills
- GET /api/matches?userId={id}
- POST /api/exchanges
- PATCH /api/exchanges/{id}/accept
- PATCH /api/exchanges/{id}/decline

## UI/UX Notes
- Keep the design clean and minimal
- Show skill tags clearly
- Use simple cards and forms
- Make actions obvious for request/accept flows

## Acceptance Criteria
- The app loads with navigation to the main sections.
- A user can view and edit their profile skills.
- A user can see match suggestions.
- A user can create and view exchange requests.

## Example User Story
As a frontend developer, I want a clear page structure and reusable components so I can build the MVP quickly and consistently.
