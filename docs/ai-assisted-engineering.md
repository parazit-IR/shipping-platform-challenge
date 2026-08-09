## AI-Assisted Engineering — Meeting Summary

In this challenge, I used AI as an **analysis, drafting, and implementation assistant**, not as the architecture decision-maker.

My overall approach was:

**AI proposes → I review against the requirements and approved architecture → I correct or reject → the final decision remains candidate-owned.**

### Tools Used

- **OpenAI ChatGPT** — requirements analysis, Event Storming review, domain modelling discussion, architecture reasoning, failure and reliability analysis, code review, and candidate validation.
- **OpenAI Codex** — repository-aware document/code generation, implementation of the Create Booking vertical slice, iterative corrections, build/test fixes, and repository auditing.

These tools were assistants, not architecture decision-makers.

### Representative Prompt Examples

**Prompt Example 1 — Requirements Analysis**

> Act as a Domain-Driven Design business analyst.
>
> Analyze only the supplied Backend Architecture Challenge.
>
> Produce:
> 1. Explicit business requirements
> 2. Business rules and invariants
> 3. Ambiguities
> 4. Open business questions
> 5. Reasonable assumptions, clearly labelled as assumptions
> 6. A draft ubiquitous language glossary
>
> Do not propose technical architecture.
>
> For each extracted item, identify the supporting section of the challenge.

I reviewed that output rather than accepting it blindly. Unsupported or overreaching suggestions were rejected or reclassified. Representative examples:

- Capacity Reservation TTL was rejected as unsupported.
- Technical Payment Retry was separated from Business Payment Retry.
- Shipment cardinality remained unresolved.

**Prompt Example 2 — Create Booking Implementation**

> Implement only the Create Booking vertical slice.
>
> Preserve the reviewed Modular Monolith and Lightweight Hexagonal Architecture.
>
> Agreement eligibility must succeed before Booking creation.
>
> Booking must not access Commercial persistence directly.
>
> `BookingCreated` remains a Domain Event.
>
> Do not introduce Kafka, RabbitMQ, MediatR, CQRS, Event Sourcing, or Saga frameworks.
>
> Keep the implementation deliberately small.
>
> Build the solution and run all tests before claiming completion.

The generated implementation was reviewed before acceptance. Representative corrections included:

- `Booking` namespace/type collision
- unsafe Value Object construction
- `Origin` and `Destination` missing as Value Objects
- Commercial eligibility incorrectly placed in the API Host
- shared DbContext weakening module isolation
- Commercial Domain → Application dependency violation
- EF Core version and mapping issues
- Testcontainer connection-string configuration

### 1. Requirements Analysis

AI helped me extract requirements, invariants, assumptions, ambiguities, and open questions.

But I did not accept everything it generated.

For example:

* AI assumed Capacity Reservations should have a TTL. I rejected that because the challenge does not define one.
* I separated Technical Payment Retry from Business Payment Retry.
* I classified expired-Quotation rejection during acceptance as derived behavior, not an explicit requirement.
* I kept Shipment cardinality unresolved because the challenge does not define how many Shipments a Booking may create.

A key principle was keeping a clear distinction between:

**Explicit Requirement / Derived Behavior / Assumption / Open Question**

This also meant reviewing every generated statement against the source challenge and the approved architecture before keeping it.

### 2. Event Storming

AI helped generate the initial Commands, Events, Policies, and candidate boundaries.

I reviewed and corrected the model to avoid inventing business behavior.

Some important corrections were:

* Booking creation cannot succeed before required Agreement validation succeeds.
* I removed `ExpireQuotation` because the challenge does not define such a Command.
* I did not treat Deferred Payment as the same thing as Credit.
* I rejected `PaymentFailed -> ReleaseCapacity` as a confirmed rule because that behavior is still unresolved.
* Candidate Aggregates and Bounded Contexts remained candidates during Event Storming.

So I used Event Storming for **domain discovery**, not for making final architecture decisions.

### 3. Domain Design

In the Domain Design, I avoided turning every business noun into an Aggregate.

The main decisions were:

* `Booking` = Aggregate Root
* `Quotation` = recommended Aggregate Root
* `Agreement` = candidate Aggregate Root / domain decision model
* `Voyage` = provisionally preferred Aggregate Root
* `ContainerRequest` = provisional Value Object
* `Payment` and `Shipment` = candidate Aggregate Roots

I also established that the full flow:

`Quotation -> Capacity -> Payment -> Booking -> Shipment`

is neither one Aggregate nor one transaction.

Each domain authority keeps its own consistency boundary.

### 4. Architecture

I selected a **Modular Monolith**, not Microservices.

The reason is that the domain has meaningful boundaries, but the challenge does not provide evidence requiring:

* independent deployment;
* independent scaling;
* separate teams;
* distributed fault isolation.

So the architecture principle became:

**Microservice-ready, not Microservice-first.**

Inside each module, I use a **Lightweight Hexagonal Architecture**.

The Domain remains independent from ASP.NET Core, EF Core, database technology, and messaging infrastructure, while unnecessary abstractions are avoided.

### 5. Booking Workflow

I first considered direct module chaining:

`Pricing -> Voyage -> Payment -> Booking -> Shipment`

I rejected it because process knowledge would become distributed across multiple modules.

Instead, I selected:

`BookingFulfilmentProcessManager`

inside the Booking Application layer.

The Process Manager coordinates the workflow, but it does not own the business decisions.

For example:

* Pricing owns Quotation decisions.
* Voyage owns Capacity decisions.
* Payment owns settlement outcomes.
* Booking owns confirmation.
* Shipment owns Shipment creation.

The Process Manager only coordinates those authoritative outcomes.

### 6. Consistency and Failure Handling

One important principle is:

**Compensation is not rollback.**

For example:

`ReserveCapacity`

commits successfully.

If the Booking is later cancelled:

`ReleaseCapacity`

is a new compensating business transaction.

It is not a rollback of the original reservation transaction.

I also intentionally avoided inventing missing business rules.

For example:

`PaymentFailed`
→ Booking cannot confirm.

But I did not automatically define:

`PaymentFailed -> ReleaseCapacity`

because that behavior is still unresolved.

Similarly:

`BookingConfirmed`
→ `ShipmentCreationFailed`

does not automatically roll back Booking confirmation.

This is a **forward recovery** scenario.

### 7. Reliability Strategy

For reliability, I deliberately did not claim end-to-end exactly-once delivery.

The selected reliability model is:

**At-least-once delivery + Idempotency + Local atomic transactions = Effectively-once business effects**

For producer-side reliability, I selected **Transactional Outbox**.

The important rule is:

`Aggregate state + Outbox record`

must commit in the same local transaction.

For duplicate processing, Inbox or deduplication is used only where necessary.

I also separated three forms of idempotency:

* Domain Idempotency
* Consumer / Message Idempotency
* Operation Idempotency

For example, if `ReserveCapacity` times out, the caller cannot assume it failed.

The same `OperationId` is reused so a technical retry does not create another reservation.

For Payment callbacks:

`Deduplication identity + Payment transition + Outbox`

must be handled atomically.

I also distinguish business failure from technical failure.

For example:

`PaymentFailed`

is a valid business outcome and should not go to a DLQ.

A message that repeatedly fails because of a technical processing problem may instead go to a failed-message or quarantine mechanism.

### 8. Create Booking Vertical Slice — AI-Assisted Implementation Review

AI was used to generate the initial `Create Booking` vertical slice and to iterate on candidate-reviewed corrections.

The initial implementation was not accepted as-is.

During review, several issues were identified and corrected:

* a `Booking` namespace/type collision caused a build failure and was fixed without weakening the domain naming;
* identifier Value Objects were changed to prevent invalid public construction;
* `Origin` and `Destination` were implemented as Value Objects to match the reviewed Domain Design;
* Agreement eligibility logic was moved out of the API Host into the Commercial module, preserving Commercial as the authoritative context;
* Booking and Commercial persistence were separated into `BookingDbContext` and `CommercialDbContext`;
* a Commercial Domain → Application dependency was corrected to preserve the intended dependency direction;
* EF Core package versions and PostgreSQL column mappings were aligned;
* integration-test configuration was corrected so the API used the PostgreSQL Testcontainer connection rather than the normal local database.

The final candidate-reviewed implementation preserved the documented architecture:

* Booking and Commercial remain independent modules.
* `BookingCreated` remains a Domain Event.
* Draft Booking may initially have no `ContainerRequest`.
* Agreement eligibility is checked before Booking creation.
* Booking does not directly access Commercial persistence.
* Commercial remains authoritative for Agreement eligibility.
* Module persistence boundaries remain separate even though the modules currently use the same PostgreSQL database.

Final verification:

* Build: 0 warnings, 0 errors
* Booking tests: 16 passed
* Commercial tests: 2 passed
* API integration tests: 2 passed
* Total: 20 passed, 0 failed, 0 skipped

## Final Summary

If I had to summarize my AI-assisted approach in one statement:

> I used AI to accelerate requirements analysis, Event Storming, domain modelling, architecture exploration, reliability design, and initial implementation, but I treated every AI output as a proposal. I reviewed generated designs and code against the challenge and the approved architecture, rejected unsupported assumptions, corrected architectural and implementation defects, preserved unresolved business questions, and kept the final decisions candidate-owned.

Good examples that demonstrate this ownership are:

* I rejected automatic Capacity Reservation TTL.
* I rejected automatic capacity release after Payment failure.
* I separated Technical Payment Retry from Business Payment Retry.
* I rejected direct module-to-module workflow chaining.
* I selected an explicit Process Manager.
* I rejected rollback across Aggregate boundaries.
* I rejected exactly-once delivery.
* I rejected broker-first architecture.
* I kept Kafka and RabbitMQ out of the current Modular Monolith.
* I separated Domain Events, Integration Events, and durable internal process messages.
* I reviewed and corrected AI-generated implementation where it violated module boundaries, dependency direction, domain modelling, persistence isolation, or test infrastructure.
