# Shipping Platform Backend Architecture Challenge

This repository contains a candidate-reviewed backend architecture solution for a shipping platform challenge. It demonstrates Domain-Driven Design, a Modular Monolith, Lightweight Hexagonal Architecture, explicit module boundaries, documented consistency and reliability design, and one implemented vertical slice: Create Booking. The full shipping workflow is designed and documented, but it is not fully implemented in source code.

## Challenge Scope

The full business flow under design is:

Create Booking  
→ Validate Agreement  
→ Add Container Requests  
→ Request Quotation  
→ Calculate Price  
→ Accept Quotation  
→ Reserve Voyage Capacity  
→ Process Payment or Validate Credit  
→ Confirm Booking  
→ Create Shipment

Only the **Create Booking** vertical slice is currently implemented in code. The remaining flow is architecturally designed and documented in the repository.

## Architecture Summary

The selected architecture is a **Modular Monolith** with DDD-oriented module boundaries and **Lightweight Hexagonal Architecture** inside modules. Aggregates keep local consistency boundaries. Cross-module collaboration uses explicit contracts instead of shared ORM entities or direct database access.

The design principle is:

**Microservice-ready, not Microservice-first.**

Microservices were not selected because the challenge does not provide evidence requiring:

- independent deployment
- independent scaling
- separate teams
- distributed fault isolation

The documented future fulfilment workflow uses an explicit `BookingFulfilmentProcessManager` for cross-module coordination, but that is a design decision only and is not implemented in the current source slice.

## Modules

Reviewed modules:

- Commercial
- Booking
- Pricing
- Voyage
- Payment
- Shipment

Implemented in source:

- Booking
- minimal Commercial capability required by Create Booking
- API Host / composition root
- PostgreSQL persistence
- unit, application, and integration tests

Architecturally designed but not yet implemented:

- Pricing
- Voyage
- Payment
- Shipment
- `BookingFulfilmentProcessManager`
- Outbox-based durable workflow infrastructure

## Current Project Structure

```text
.
├── src
│   ├── ShippingPlatform.Api
│   │   ├── Contracts
│   │   ├── Controllers
│   │   ├── ErrorHandling
│   │   ├── Infrastructure
│   │   │   ├── Booking
│   │   │   └── Persistence
│   │   │       ├── Booking
│   │   │       └── Commercial
│   │   ├── Program.cs
│   │   └── ShippingPlatform.Api.csproj
│   ├── ShippingPlatform.Modules.Booking
│   │   ├── Application
│   │   ├── Domain
│   │   └── ShippingPlatform.Modules.Booking.csproj
│   └── ShippingPlatform.Modules.Commercial
│       ├── Application
│       ├── Domain
│       └── ShippingPlatform.Modules.Commercial.csproj
├── tests
│   ├── ShippingPlatform.Api.IntegrationTests
│   │   ├── Infrastructure
│   │   └── ShippingPlatform.Api.IntegrationTests.csproj
│   ├── ShippingPlatform.Modules.Booking.Tests
│   │   ├── Application
│   │   ├── Domain
│   │   └── ShippingPlatform.Modules.Booking.Tests.csproj
│   └── ShippingPlatform.Modules.Commercial.Tests
│       ├── Application
│       └── ShippingPlatform.Modules.Commercial.Tests.csproj
└── docs
    ├── architecture.md
    ├── event-catalog.md
    ├── requirements-analysis.md
    ├── ai-assisted-engineering.md
    └── diagrams
        ├── architecture.md
        ├── booking-sequence.md
        ├── context-map.md
        └── event-storming.md
```

## Create Booking Vertical Slice

Implemented flow:

```text
POST /api/bookings
    ↓
BookingsController
    ↓
CreateBookingHandler
    ↓
IAgreementEligibilityChecker
    ↓
Host Adapter
    ↓
Commercial eligibility capability
    ↓
Booking.Create(...)
    ↓
BookingCreated Domain Event
    ↓
IBookingRepository
    ↓
BookingDbContext
    ↓
PostgreSQL
    ↓
201 Created
```

Responsibilities:

- API Host: HTTP concerns, request validation, composition/DI, error mapping, and infrastructure wiring.
- Booking Application: use-case orchestration.
- Booking Domain: Aggregate invariants and `BookingCreated` Domain Event.
- Commercial: authoritative Agreement eligibility decision required before creation.
- Infrastructure: EF Core, PostgreSQL, persistence adapters, startup initialization.

## Important Business and Domain Rules

Relevant reviewed rules for the implemented slice:

- Booking requires a Customer reference.
- Booking requires an Agreement reference.
- Agreement eligibility must succeed before Booking creation.
- Draft Booking may initially have zero `ContainerRequests`.
- `RequestQuotation()` requires at least one `ContainerRequest`.
- `BookingCreated` is raised only after successful Booking creation.

The Agreement-to-Customer ownership check follows accepted assumption **A-03**. It is used for the current slice, but it is still part of the reviewed assumption set rather than a broader newly invented business model.

## Domain Event

`BookingCreated` is currently a **Domain Event**.

It is **not** currently:

- a Kafka event
- a RabbitMQ message
- an Integration Event
- a broker publication

The architecture distinguishes between:

- Domain Event
- Integration Event
- durable internal continuation message

Only the Domain Event behavior is implemented in the current slice.

## Persistence

The current persistence approach uses **one PostgreSQL database** with separate logical module schemas and DbContexts:

- `BookingDbContext` → `booking` schema
- `CommercialDbContext` → `commercial` schema

Important constraints preserved in code:

- Booking does not query Commercial DbSets.
- Commercial does not query Booking DbSets.
- there are no cross-module EF navigation properties.
- module communication uses explicit contracts rather than shared ORM objects.

This is **not** a separate-physical-database design.

## Running The Project

### Prerequisites

- .NET SDK compatible with [global.json](global.json)
  - currently `8.0.100` with roll-forward `latestFeature`
- Docker
- Docker Compose

### Start PostgreSQL

The repository includes [docker-compose.yml](docker-compose.yml) for local PostgreSQL:

```bash
docker compose up -d
```

This starts PostgreSQL with:

- image: `postgres:16`
- database: `shipping_platform`
- username: `postgres`
- password: `postgres`
- host port: `5432`

### Restore And Build

```bash
dotnet restore
dotnet build
```

### Run The API

```bash
dotnet run --project src/ShippingPlatform.Api/ShippingPlatform.Api.csproj
```

The implemented endpoint path is:

```text
POST /api/bookings
```

The repository does **not** pin a fixed HTTP port in application configuration. Use the startup output from `dotnet run` or your preferred ASP.NET Core hosting configuration to determine the active local URL.

## Create Booking Example

Example request:

```http
POST /api/bookings
Content-Type: application/json
```

```json
{
  "customerId": "customer-1",
  "agreementId": "agreement-1",
  "origin": "Bandar Abbas",
  "destination": "Hamburg",
  "requestedVoyageId": "voyage-1"
}
```

Representative success response:

```json
{
  "bookingId": "9c8c6f5c0b0346b2bf4f7f1c78d4c4ce",
  "status": "Draft"
}
```

For successful creation, eligible Commercial data must already exist. The repository does not provide a general production seed-data workflow; the integration tests seed only the minimal test data required for the implemented slice.

## Testing

Run all tests with:

```bash
dotnet test
```

Current test layers:

- Booking Domain and Application tests
- Commercial tests
- API integration tests using PostgreSQL Testcontainers

Latest candidate-verified result:

- Build: `0 warnings`, `0 errors`
- Booking tests: `16 passed`
- Commercial tests: `2 passed`
- API integration tests: `2 passed`
- Total: `20 passed`, `0 failed`, `0 skipped`

## Reliability Design

The repository documents a future reliability model that is **designed**, not fully implemented in the current slice.

Key design principles:

- at-least-once durable delivery
- idempotency
- local atomic transactions
- Transactional Outbox where committed state must reliably trigger later processing
- no end-to-end exactly-once claim
- business failures are different from technical failures

In summary:

**At-least-once + Idempotency + Local atomic transactions = Effectively-once business effects**

The Outbox dispatcher is **not** implemented in the current Create Booking slice.

## Booking Fulfilment Coordination

The designed post-quotation workflow is:

`QuotationAccepted`  
→ `ReserveCapacity`  
→ Payment / Credit branch  
→ `ConfirmBooking`  
→ `CreateShipment`

The architectural coordination mechanism for that future workflow is:

`BookingFulfilmentProcessManager`

Status:

**NOT IMPLEMENTED** in the current source slice.

It is designed to coordinate authoritative module outcomes, not to own Pricing, Capacity, Payment, Booking, or Shipment business decisions.

## Failure Handling

Documented principles preserved by the design:

- Compensation is a new business action, not rollback.
- `PaymentFailed` prevents confirmation.
- `PaymentFailed` does not automatically imply `ReleaseCapacity`.
- Shipment creation failure does not automatically undo Booking confirmation.
- business failures should not be sent to a technical DLQ merely because the workflow stops.

The current implementation does not attempt to resolve broader failure-handling hotspots beyond the Create Booking slice.

## Unresolved Business Questions

The solution intentionally preserves unresolved business questions rather than inventing behavior.

Representative examples:

- Capacity Reservation expiration
- capacity behavior after `PaymentFailed`
- Business Payment Retry
- deferred Payment satisfaction
- cancellation consequences
- refund / fee policy
- Shipment cardinality
- credit lifecycle

The canonical hotspot list remains in [docs/architecture.md](docs/architecture.md), Section `1.14`.

## AI-Assisted Engineering

AI was used as an analysis, drafting, and implementation assistant. The candidate reviewed, corrected, and rejected unsupported AI output.

Representative corrections include:

- rejecting unsupported Capacity Reservation TTL
- separating technical and business Payment retry
- preserving unresolved `PaymentFailed` capacity behavior
- correcting generated module dependency violations
- correcting generated persistence and test infrastructure issues

See: [docs/ai-assisted-engineering.md](docs/ai-assisted-engineering.md)

## Documentation Index

- [Architecture](docs/architecture.md)
- [Requirements Analysis](docs/requirements-analysis.md)
- [Event Catalog](docs/event-catalog.md)
- [AI-Assisted Engineering](docs/ai-assisted-engineering.md)
- [Event Storming](docs/diagrams/event-storming.md)
- [Context Map](docs/diagrams/context-map.md)
- [Architecture Diagram](docs/diagrams/architecture.md)
- [Booking Sequence Diagram](docs/diagrams/booking-sequence.md)

## Design Principles

- Business authority stays inside the owning module.
- Aggregate boundaries define local consistency.
- Cross-module communication uses explicit contracts.
- Domain does not depend on frameworks or infrastructure.
- Compensation is not rollback.
- Reliability is built from at-least-once plus idempotency, not exactly-once claims.
- unresolved business rules remain explicit.
- architecture complexity must be justified.
