# Senior Developer Guidance for Community Skill Exchange

## Purpose
This document defines the engineering standards and implementation expectations for building the Community Skill Exchange MVP.

## Core Development Principles
- Follow clean code principles
- Keep solutions simple and maintainable
- Prefer readability over cleverness
- Write small, focused, testable units of work
- Make the MVP demoable before optimizing

## SOLID Principles
### Single Responsibility Principle (SRP)
Each class or service should have one clear responsibility.

### Open/Closed Principle (OCP)
Design modules to be extensible without requiring major changes.

### Liskov Substitution Principle (LSP)
Derived types should be substitutable for their base types.

### Interface Segregation Principle (ISP)
Prefer small, focused interfaces over large general-purpose ones.

### Dependency Inversion Principle (DIP)
Depend on abstractions rather than concrete implementations where appropriate.

## Recommended Design Patterns
- Repository pattern for data access abstraction
- Service layer pattern for business logic
- DTO pattern for API contracts
- Dependency Injection for loose coupling
- Factory or strategy pattern where branching logic becomes complex

## Backend Standards
- Use ASP.NET Core Web API with .NET 6
- Keep controllers thin and delegate logic to services
- Use DTOs for request/response payloads
- Validate request models with Data Annotations or FluentValidation
- Use async/await for I/O-bound operations
- Keep exception handling centralized and consistent

## Exception Handling Pattern
- Do not expose raw exception details to clients
- Use global exception middleware or exception filters
- Return meaningful problem details for API errors
- Log exceptions with context
- Use consistent error response shapes

### Suggested error response shape
```json
{
  "success": false,
  "message": "A descriptive error message",
  "details": []
}
```

## Data Access Standards
- Use Entity Framework Core for persistence
- Keep EF models and API DTOs separate
- Use migrations for schema changes
- Avoid direct SQL unless necessary for MVP
- Ensure nullable reference types are handled properly

## Frontend Standards
- Use React functional components and hooks
- Keep components small and reusable
- Separate presentational components from container logic
- Avoid overusing global state for MVP
- Use clear prop contracts and simple data flow

## Testing Expectations
- Add unit or integration tests where practical
- Validate API behavior through Swagger and sample requests
- Validate frontend behavior with simple manual testing for the MVP

## Coding Style Expectations
- Use meaningful names for classes, methods, and variables
- Keep methods short and focused
- Use consistent naming conventions
- Add comments only where necessary for complex logic
- Follow formatting conventions consistently

## Delivery Expectations for This Project
- Build incrementally by feature slice
- Validate each feature before moving on
- Keep the architecture simple enough for a hackathon prototype
- Favor working demo over over-engineering
