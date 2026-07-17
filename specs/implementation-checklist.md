# Implementation Checklist

Use this checklist to implement and validate the MVP incrementally.

## Phase 1 - User Profile and Skill Listing
- [x] Create backend project structure
- [x] Set up EF Core and SQL Server connection
- [x] Create User, Skill, and UserSkill entities
- [x] Implement POST /api/users
- [x] Implement GET /api/users/{id}
- [x] Implement PUT /api/users/{id}
- [x] Implement POST /api/users/{id}/skills
- [x] Implement DELETE /api/users/{id}/skills/{skillId}
- [x] Enable Swagger
- [x] Test API with Swagger and sample requests
- [x] Build React profile page
- [x] Connect profile page to backend
- [x] Verify create/edit skill flow

## Phase 2 - Skill Matching
- [x] Implement matching service logic
- [x] Implement GET /api/matches?userId={id}
- [x] Implement GET /api/matches/{userId}/suggestions
- [x] Enable Swagger for new endpoints
- [ ] Test matching responses with sample data
- [x] Build Discover page in React
- [x] Show match cards and skill context
- [x] Connect frontend to matching API
- [ ] Verify match display works

## Phase 3 - Exchange Session Workflow
- [x] Create ExchangeSession entity
- [x] Implement POST /api/exchanges
- [x] Implement GET /api/exchanges?userId={id}
- [x] Implement PATCH /api/exchanges/{id}/accept
- [x] Implement PATCH /api/exchanges/{id}/decline
- [x] Enable Swagger for exchange endpoints
- [ ] Test request/accept/decline flows
- [x] Build requests and sessions UI in React
- [x] Connect request workflow to backend
- [ ] Verify end-to-end exchange flow

## Cross-Cutting Tasks
- [ ] Add sample seed data for demo
- [ ] Ensure error handling is basic but clear
- [ ] Validate API responses and frontend rendering
- [ ] Prepare demo scenario for hackathon presentation
