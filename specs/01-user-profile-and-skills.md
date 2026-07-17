# Feature Spec 01: User Profile and Skill Listing

## Summary
Allow users to create a profile and declare which skills they can teach and which they want to learn.

## Goals
- Create a simple identity for each user
- Capture teach/learn preferences in a structured way
- Support future matching based on these preferences

## Scope
Included in MVP:
- User registration/profile creation
- Basic bio and contact information
- Skill tags with teach/learn intent

Out of scope for MVP:
- Advanced verification
- Rich profile photos
- Private messaging

## Functional Requirements
1. A user can create a profile with name, bio, and email.
2. A user can add skills they can teach.
3. A user can add skills they want to learn.
4. A user can update or remove skills from their profile.

## Backend API
- POST /api/users
- GET /api/users/{id}
- PUT /api/users/{id}
- POST /api/users/{id}/skills
- DELETE /api/users/{id}/skills/{skillId}

## Data Model
### User
- Id
- Name
- Bio
- Email
- AvatarUrl
- CreatedAt

### Skill
- Id
- Name
- Category

### UserSkill
- Id
- UserId
- SkillId
- PreferenceType (Teach/Learn)
- ProficiencyLevel

## Frontend UI
- ProfilePage
- ProfileForm
- SkillSelector
- SkillBadgeList

## Acceptance Criteria
- A user can create a profile successfully.
- A user can add at least one teach skill and one learn skill.
- The profile data is saved and returned by the API.

## Example User Story
As a user, I want to create a profile and list skills I can teach and learn so that other members can find me.
