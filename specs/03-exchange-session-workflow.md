# Feature Spec 03: Exchange Session Workflow

## Summary
Allow users to request a skill exchange session with a matched person and manage the request lifecycle.

## Goals
- Turn a match into a concrete action
- Support a simple request/accept workflow
- Keep the prototype lightweight and demo-friendly

## Scope
Included in MVP:
- Create exchange request
- Accept or decline request
- Track session status

Out of scope for MVP:
- Messaging or calendar integration
- Payment or rating system
- Complex scheduling logic

## Functional Requirements
1. A user can send a request to another user for a skill exchange.
2. The receiver can accept or decline the request.
3. The system stores the current status of the request.
4. Users can view their incoming and outgoing requests.

## Backend API
- POST /api/exchanges
- GET /api/exchanges?userId={id}
- PATCH /api/exchanges/{id}/accept
- PATCH /api/exchanges/{id}/decline
- GET /api/exchanges/{id}

## Data Model
### ExchangeSession
- Id
- RequesterId
- ReceiverId
- RequestedSkillId
- OfferedSkillId
- Status
- Notes
- RequestedAt
- AcceptedAt

## Frontend UI
- ExchangeRequestModal
- RequestsInboxPage
- SessionCard
- SessionDetailPage

## Acceptance Criteria
- A user can create a request for a session.
- The receiver can accept or decline it.
- The request status updates correctly in the UI and API.

## Example User Story
As a user, I want to request a session with someone who can teach me a skill and manage that request so I can start an exchange.
