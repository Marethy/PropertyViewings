# PropertyViewings
# PropertyViewings — Property Viewing Slots API

## How to run

1. Update the `DefaultConnection` string in `appsettings.json` if needed (defaults to local SQL Server).
2. `dotnet ef database update --project source/PropertyViewings.Infrastructure --startup-project source/PropertyViewings.API`
3. `dotnet run --project source/PropertyViewings.API`
4. Open `/scalar/v1` for the interactive API docs

## What I've done

- Applied Clean Architecture (Domain / Application / Infrastructure / API) with Repository + Unit of Work patterns, aiming for a structure that scales even though this is a small challenge project
- Modern, lightweight libraries: EF Core 10 (SQL Server), Mapster (mapping), Scalar (OpenAPI UI), xUnit + Moq + FluentAssertions (testing)
- Included unit tests covering the core booking rules — grid alignment, business hours, conflict detection, search
- Centralized exception handling via middleware, with a typed exception hierarchy (`BadRequestException`, `NotFoundException`, `ConflictException`) mapped to proper HTTP status codes
- Prevented double-booking with a unique DB constraint on `(PropertyId, StartTime)`, backed by an application-level availability check for fast feedback — the constraint is the real safeguard against two simultaneous requests for the same slot

## Assumptions made

- Viewing slots must start on a `:00`/`:30` grid boundary (e.g. 09:00, 09:30) — rejected otherwise
- Business hours (09:00–20:00) apply every day of the week, no weekend exclusion

In reality, these would be confirmed with the client and validated carefully against actual requirements before starting implementation, not assumed.

## What I'd do next

**In 1 month**
- Add supporting services: Notification (booking confirmations/reminders), User/Identity (proper agent & buyer accounts instead of a plain string `UserId`)
- Add integration tests (currently unit tests only)
- Add Redis caching for the availability-search endpoint (read-heavy)
- Add optimistic concurrency (`RowVersion`) to protect update/cancel flows, complementing the unique-index protection already in place for booking creation
- Add authentication/authorization (JWT) and tighten input validation — the API currently has no auth layer, which is fine for this challenge but wouldn't be acceptable beyond it

**In 6 months**
- Migrate to microservices, following the pattern from my own [E-commerce_Microservice_AspNetCore](https://github.com/Marethy/E-commerce_Microservice_AspNetCore): a Property service (catalog), Booking service (viewings), Availability service (slot inventory), Identity service, Notification service, an API Gateway, and a Saga orchestrator for the cross-service booking workflow
- AI-powered property search (multimodal, image + text) — an area I worked on in my thesis
- React web app + React Native mobile app on top of the API

## AI usage

- Used Claude to analyze the ticket/requirements and talk through the approach before writing any code
- Reused generic scaffolding patterns from my own prior project (global exception handling, generic repository, unit of work) with Claude's help, for consistency with how I already build APIs
- Claude assisted with writing code, but the implementation was planned and directed by me
- I made the architecture and tech-stack decisions (Clean Architecture, no CQRS/MediatR, SQL Server, .NET 10) — Claude did not choose these