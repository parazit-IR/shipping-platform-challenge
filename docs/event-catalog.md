# Event Catalog

This Event Catalog documents business events discovered and retained through Requirements Analysis, Event Storming, Domain Design, and Architecture review.

Domain Events and Integration Events are not automatically the same thing. A Domain Event belongs to the owning Domain Model. An Integration Event is a stable cross-module contract. A durable internal process continuation message is not automatically an Integration Event. Not every Domain Event requires Outbox delivery. Transport mechanism does not define whether something is a business event.

## Event Catalog

| Event Name | Business Meaning | Producer | Consumer(s) | Trigger | Key Data | Event Type | Delivery / Failure Handling |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `BookingCreated` | A new Booking Aggregate has been successfully created after the required creation-time Customer / Agreement eligibility checks succeeded. | Booking | None required currently; may remain internal. | Successful `CreateBooking` transaction. | `BookingId`, `CustomerId`, `AgreementId`, `Origin`, `Destination`, `RequestedVoyageId` where available, `OccurredAt` | Domain Event | Represents an already committed Booking fact. If it remains transient and internal, no durable delivery mechanism is required. If future cross-module consumers justify an Integration Event representation, that contract must be designed explicitly rather than exposing the Domain Event directly. |
| `QuotationRequested` | Booking has reached the point where quotation may be requested. The Booking invariant requiring at least one `ContainerRequest` has already succeeded. | Booking | No external event consumer is required by default. | Successful `RequestQuotation` transition in Booking. | `BookingId`, `CustomerId`, `AgreementId`, `Origin`, `Destination`, `RequestedVoyageId`, boundary-safe container-demand data, `OccurredAt` | Domain Event | Does not automatically imply asynchronous communication. Booking Application may react internally and invoke an explicit Pricing module capability using boundary-safe contract data. If a future Integration Event representation is needed, it should be a boundary-specific contract rather than the raw Booking Domain Event. |
| `QuotationCreated` | A new priced Quotation has been successfully created. | Pricing & Quotation | None required currently; may remain internal or be consumed by immediate application flow. | Successful quotation calculation. | `QuotationId`, `BookingId`, `Price`, `Currency`, `Expiration`, relevant offer summary, `OccurredAt` | Domain Event | Do not assume every calculated Quotation must be durably broadcast across modules. Durable publication is justified only if a real consumer requires it. |
| `QuotationAccepted` | A valid Quotation was successfully accepted. | Pricing & Quotation | `BookingFulfilmentProcessManager` | Successful `AcceptQuotation` transaction. | `QuotationId`, `BookingId`, `OccurredAt`, `Version` where applicable | Domain Event plus justified Integration Event representation for fulfilment continuation | The cross-module Integration Event may be persisted through the Transactional Outbox in the same local transaction as Quotation acceptance. Durable delivery is at-least-once. The consumer must be idempotent. Exactly-once delivery is not claimed. |
| `CapacityReserved` | Requested Voyage capacity has been successfully reserved. | Voyage & Capacity | `BookingFulfilmentProcessManager` or calling application flow that requested reservation. | Successful `ReserveCapacity` operation. | `BookingId`, `VoyageId`, `CapacityReservationId` if the model ultimately gives the reservation an identity, reserved capacity amount or demand representation, `OccurredAt` | Domain Event | The corresponding module operation may return an authoritative synchronous result to the Process Manager, but a synchronous operation result and a Domain Event are different concepts. This event is not automatically promoted to an Integration Event. If used only through the authoritative synchronous `ReserveCapacity` result, no Outbox-based Integration Event is required. Unknown technical outcome must reuse the same stable `OperationId` for safe retry, and retry must not create duplicate capacity side effects. |
| `CapacityReleased` | Previously reserved capacity has been successfully released. | Voyage & Capacity | None required by default; may be observed by process coordination when cancellation compensation needs traceability. | Successful `ReleaseCapacity` operation. | `BookingId`, `VoyageId`, `CapacityReservationId` if applicable, released capacity amount, `OccurredAt` | Domain Event | The corresponding module operation may return an authoritative synchronous result to the Process Manager or calling flow, but a synchronous operation result and a Domain Event are different concepts. Supported by accepted assumption `A-08`: Booking cancellation releases unused reserved capacity. This is not presented as an explicit source requirement. Do not automatically make it an Integration Event unless a real cross-module consumer requires durable publication. Duplicate `ReleaseCapacity` processing must not release capacity twice. |
| `PaymentSucceeded` | The settlement obligation has reached the successful business outcome. | Payment & Settlement | `BookingFulfilmentProcessManager` | Successful Payment state transition after valid settlement processing or provider callback. | `PaymentId`, `BookingId`, settlement operation reference, amount and currency where required by the boundary, `OccurredAt` | Domain Event plus justified Integration Event representation | Use Transactional Outbox plus at-least-once delivery plus idempotent consumer handling. Payment callback deduplication identity, Payment transition, and resulting Outbox message must be atomic where required. Duplicate `PaymentSucceeded` delivery must not advance the Process Manager twice. |
| `PaymentFailed` | The settlement obligation reached a genuine failed business outcome. | Payment & Settlement | `BookingFulfilmentProcessManager` | Payment processing produces authoritative business failure. | `PaymentId`, `BookingId`, business failure category or safe failure reason where appropriate, `OccurredAt` | Domain Event plus justified Integration Event representation for durable fulfilment continuation | The Payment transaction may persist the Integration Event representation through the Transactional Outbox in the same local transaction. Delivery to `BookingFulfilmentProcessManager` is at-least-once and the consumer must be idempotent. `PaymentFailed` is a business outcome. It is not a technical retry candidate, does not go to DLQ, and does not automatically release capacity. `H-08` and `H-10` remain unresolved and no behavior is invented for either. |
| `BookingConfirmed` | Booking has successfully transitioned to `Confirmed` after all required authoritative prerequisites were satisfied. | Booking | `BookingFulfilmentProcessManager` for post-confirmation continuation | Successful `ConfirmBooking` transaction. | `BookingId`, `QuotationId`, `VoyageId`, relevant authoritative outcome references, `ConfirmedAt` or `OccurredAt` | Domain Event; may also produce a durable internal continuation message; separate Integration Event representation only if explicitly exposed as a cross-module contract | For current architecture, post-confirmation fulfilment continuation must be durable. The Booking transaction may persist a durable internal continuation record through the Outbox for `BookingFulfilmentProcessManager`. That internal durable continuation message is not automatically an Integration Event merely because it is persisted. Booking confirmation remains committed if later Shipment creation fails under `A-10`. |
| `BookingCancelled` | Booking has successfully transitioned to `Cancelled`. | Booking | `BookingFulfilmentProcessManager` | Successful `CancelBooking` transaction. | `BookingId`, `VoyageId` or reservation reference where needed for process coordination, `CancelledAt` or `OccurredAt` | Domain Event; durable continuation justified when cancellation must reliably trigger capacity-release compensation | A durable continuation is justified when cancellation must reliably trigger the `A-08` capacity-release compensation. The Process Manager may then request `ReleaseCapacity` from Voyage & Capacity. Do not invent refund rules, Payment cancellation, cancellation fees, or credit restoration. `H-12` and `H-13` remain unresolved. |
| `ShipmentCreated` | A Shipment Aggregate has been successfully created for a confirmed Booking. | Shipment Execution | None required currently; may remain internal. | Successful `CreateShipment` transaction. | `ShipmentId`, `BookingId`, `CreatedAt` or `OccurredAt` | Domain Event | Do not infer `1 Booking = exactly 1 Shipment`. Shipment cardinality remains `H-16`. If no current cross-module consumer requires reliable publication, `ShipmentCreated` may remain internal. |

## Delivery And Reliability Rules

### At-least-once

Durable asynchronous Integration Events and continuation messages use at-least-once semantics. Duplicate physical delivery is allowed. Duplicate business effects are not.

### Transactional Outbox

Use the Transactional Outbox only where committed local state must reliably produce later durable processing.

Aggregate state
+
Outbox message

must commit in the same local transaction.

Not every Domain Event belongs in the Outbox. Outbox use is justified only when later durable processing is required.

### Consumer Idempotency

Duplicate-sensitive consumers must be idempotent. Where durable deduplication is required, use conceptual:

`MessageId + Consumer identity`

or an equivalent technical key.

Concurrency-safe uniqueness is required:

same consumer
+
same technical delivery identity
->
at most one processing owner.

Concrete table schemas are intentionally not defined here.

### Operation Idempotency

Unknown-outcome retries must reuse the same stable `OperationId`. The primary example is `ReserveCapacity`: if the caller times out after issuing the operation and does not know whether reservation committed, retry must reuse the same `OperationId` so the target boundary can avoid a duplicate capacity side effect.

### Retry

Only transient technical failures are retryable.

Business outcomes such as:

- `PaymentFailed`
- `CapacityReservationRejected`
- `AgreementIneligible`
- `QuotationExpired`

must not be technically retried merely because they stop the business process.

### Failed Message / Quarantine / DLQ

The current architecture has no broker. Repeated technical processing failure may enter a durable failed-message or quarantine mechanism. If a broker is introduced later, a conventional DLQ may be used. Business rejection must not enter DLQ.

## Message Envelope

The conceptual durable-message envelope contains at minimum:

- `MessageId`
- `CorrelationId`
- `CausationId`
- `MessageType` / `EventName`
- `Version`
- `OccurredAt`
- `Producer` / `Source`
- `Payload`

`MessageId` is the technical identity of one durable message.

`CorrelationId` is the trace identity for the wider process.

`CausationId` is the identity of the message or operation that caused the current message.

Business identifiers such as `BookingId` remain inside the payload. `BookingId` is not defined here as universally equal to `CorrelationId`.

## Event Versioning

**Integration Events**

Integration Events are stable cross-module contracts. Prefer additive backward-compatible change where possible. Breaking semantic or structural change requires a new major version or a new contract.

**Durable internal continuation messages**

Durable internal continuation messages may survive deployment. They must remain deserializable and interpretable by newer code, or be explicitly migrated or safely rejected.

An internal durable message is not classified as an Integration Event merely because it has a version.

## Events Not Selected

The following are not part of the selected 11-event catalog unless future requirements justify them:

- `DuplicatePaymentCallbackIgnored`
- `ExpireQuotation`
- `CreditApproved`
- `DeferredPaymentApproved`
- `ShipmentCreationFailed`

`DuplicatePaymentCallbackIgnored` is currently treated as a processing outcome, not a required Domain / Integration Event.

`ExpireQuotation` was rejected because no such business Command is supplied.

Credit and Deferred Payment remain affected by unresolved business hotspots and are not expanded here into additional selected events.

`ShipmentCreationFailed` is a required failure scenario, but whether it is represented as a durable business Event depends on the final Shipment model and recovery design. It is not forced into the selected event catalog.

## Event Flow Overview

```mermaid
flowchart TD
    BC([BookingCreated<br/>Event]) --> QR([QuotationRequested<br/>Event])
    QR --> RQ[[Request / Calculate Quotation<br/>Command / action]]
    RQ --> QC([QuotationCreated<br/>Event])
    QC --> AQ[[AcceptQuotation<br/>Command / Customer action]]
    AQ --> QA([QuotationAccepted<br/>Event])
    QA --> RCAP[[ReserveCapacity<br/>Command]]
    RCAP --> CR([CapacityReserved<br/>Event])
    CR --> PP[[ProcessPayment<br/>Command]]
    PP --> PS([PaymentSucceeded<br/>Event])
    PP --> PF([PaymentFailed<br/>Event])
    PS --> CB[[ConfirmBooking<br/>Command]]
    PF --> ST[[STOP]]
    CB --> BCF([BookingConfirmed<br/>Event])
    BCF --> CS[[CreateShipment<br/>Command]]
    CS --> SC([ShipmentCreated<br/>Event])

    BCA([BookingCancelled<br/>Event]) --> RREL[[ReleaseCapacity<br/>Command]]
    RREL --> CLR([CapacityReleased<br/>Event])
```

`ReleaseCapacity` is a Command, not an Event.

The diagram is conceptual business-event flow only. It is not a Microservice, network, transport, or deployment topology.

## Traceability And Open Questions

This Event Catalog does not resolve the following unresolved business hotspots:

- `H-07` Capacity Reservation expiration
- `H-08` capacity after Payment failure
- `H-09a` payment arrangement selection
- `H-09b` deferred-payment satisfaction
- `H-10` Business Payment Retry
- `H-11` Shipment recovery
- `H-12` cancellation consequences
- `H-13` refund / fee rules
- `H-16` Shipment cardinality
- `H-17` credit lifecycle

Section `1.14` of `docs/architecture.md` remains the canonical complete hotspot list.

This Event Catalog preserves the reviewed architecture and domain decisions only. It does not resolve, close, or reinterpret those open questions.
