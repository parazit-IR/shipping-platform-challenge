Candidate-Approved Requirements Analysis

1. Scope

This document analyzes the business requirements for a platform that manages containerized transportation services for business customers.

The business scope covers:

Customers and their commercial Agreements

Transportation Bookings

Container transportation requests

Pricing and Quotations

Voyage capacity

Payment or credit validation

Booking confirmation and cancellation

Shipment creation and execution

The terms Customer, Agreement, Pricing, Booking, Voyage, Container, Payment, and Shipment are treated as business concepts only. This analysis does not assign them to any architectural or technical structure.

Source: Sections 3–4 — Business Context and Simplified Business Definitions.

2. Explicit Business Requirements

BR-01 — Customer transportation requests

The platform must support business Customers requesting transportation of one or more Containers from an origin to a destination.

Classification: Explicit requirementSource: Section 3 — Business Context.

BR-02 — Existing Customer

A Customer must exist before a Booking can be created.

Classification: Explicit requirementSource: Section 4 — Customer.

BR-03 — Commercial Agreement

A Booking must reference an active Agreement.

An Agreement defines commercial terms between the company and a Customer and may include:

Validity period

Payment terms

Credit limit

Discount rules

Allowed routes

Allowed Container types

Classification: Explicit requirementSource: Section 4 — Agreement.

BR-04 — Quotation calculation

The business must calculate a Quotation using:

Customer

Agreement

Origin

Destination

Voyage

Container type

Container quantity

A Quotation must include:

Price

Currency

Price breakdown

Expiration date

Classification: Explicit requirementSource: Section 4 — Pricing.

BR-05 — Booking information

A Booking represents a Customer's transportation request.

Across its lifecycle, a Booking contains or acquires:

Customer

Agreement

Origin

Destination

Requested Voyage

Container Requests

Quotation reference

Status

A Draft Booking may not yet contain Container Requests or a Quotation reference. Stage-specific completeness rules are described separately as accepted assumptions.

Classification: Explicit business definition plus lifecycle interpretationSource: Section 4 — Booking; Section 5 — Main Business Flow.

BR-06 — Container requests

A Booking may request one or more Containers.

Each Container Request includes:

Type

Size

Quantity

Weight

Example types include:

Dry

Reefer

OpenTop

Tank

Classification: Explicit requirementSource: Section 4 — Container.

BR-07 — Voyage and capacity

A Voyage represents a scheduled transportation journey and includes:

Origin

Destination

Departure date

Arrival date

Total capacity

Available capacity

Status

The system must prevent overbooking, including when concurrent requests attempt to reserve the last available capacity.

Classification: Explicit requirementSource: Section 4 — Voyage.

BR-08 — Payment arrangements

Payment represents settlement of the amount related to a Booking.

An Agreement may permit:

Immediate payment

Deferred payment

Credit-based confirmation

Classification: Explicit requirementSource: Section 4 — Payment.

BR-09 — Safe payment processing

The business process must ensure that:

A technical retry does not charge the Customer twice.

Duplicate payment callbacks do not produce duplicate Booking confirmations.

A Booking is not confirmed before its applicable payment requirements are satisfied.

Classification: Explicit requirementSource: Section 4 — Payment.

BR-10 — Shipment creation

A Shipment represents operational execution of a confirmed Booking.

A Shipment may only be created for a confirmed Booking.

Classification: Explicit requirementSource: Section 4 — Shipment.

BR-11 — Physical Container allocation

Actual physical Containers may be allocated after Booking confirmation.

Classification: Explicit capability; whether allocation is mandatory is unspecifiedSource: Section 4 — Container.

BR-12 — Booking cancellation

The challenge requires the design to support and reason about Booking cancellation, including cancellation after Voyage capacity has already been reserved.

Classification: Challenge-required business capabilitySource: Section 4 — Booking lifecycle; Section 5 — Failure Scenario 8; Section 7 — Event Storming scope.

3. Booking, Payment, and Shipment Lifecycle States

3.1 Booking lifecycle

The minimum Booking lifecycle states are:

Draft

QuotationRequested

Quoted

PendingCapacity

PendingPayment

Confirmed

Cancelled

Completed

The challenge defines these states but does not define every permitted state transition.

Source: Section 4 — Booking.

3.2 Payment lifecycle

The minimum Payment lifecycle states are:

Pending

Processing

Succeeded

Failed

Cancelled

The challenge does not define business retry transitions or the precise distinction between Failed and Cancelled.

Source: Section 4 — Payment.

3.3 Shipment lifecycle

The minimum Shipment lifecycle states are:

Planned

Loaded

InTransit

Delivered

Completed

The distinction between Delivered and Completed is not defined.

Source: Section 4 — Shipment.

4. Business Rules and Invariants

The following are confirmed business rules unless explicitly marked as a derived implication, provisional rule, or assumption.

INV-01 — Customer existence

A Booking cannot be created unless the referenced Customer exists.

Classification: Explicit invariantSource: Section 4 — Customer.

INV-02 — Eligible Agreement

A Booking must reference an Agreement that is active and valid for the Booking.

The challenge uses both the terms "active Agreement" and "valid Agreement", but does not define their precise business distinction.

Classification: Explicit rule with ambiguous terminologySource: Section 4 — Agreement and Booking.

INV-03 — Container Request before quotation

A Booking must contain at least one Container Request before quotation can be requested.

Classification: Explicit invariantSource: Section 4 — Booking.

INV-04 — Valid Quotation before confirmation

A Booking must have a valid Quotation before confirmation.

An expired Quotation cannot be used to confirm a Booking.

Classification: Explicit invariantSource: Sections 4 — Pricing and Booking.

INV-05 — Expired Quotation acceptance

Because "Quotation expires before acceptance" is an explicit failure scenario, the current design assumes that acceptance of an already expired Quotation is rejected.

This is not promoted to a separately stated business requirement.

Classification: Derived expected behaviorSource: Section 5 — Failure Scenario 2.

INV-06 — Capacity reservation

A Booking must reserve Voyage capacity before confirmation.

Classification: Explicit invariantSource: Section 4 — Booking.

INV-07 — No overbooking

Successful capacity reservations must not exceed the available Voyage capacity, including under concurrent requests.

Classification: Explicit invariantSource: Section 4 — Voyage.

INV-08 — Payment or credit satisfaction

A Booking cannot be confirmed until the applicable immediate-payment, deferred-payment, or credit requirements are satisfied.

Classification: Explicit invariantSource: Section 4 — Payment.

INV-09 — No duplicate charge

Repeated technical processing of the same payment obligation must not charge the Customer twice.

Classification: Explicit invariantSource: Section 4 — Payment.

INV-10 — No duplicate confirmation

Duplicate delivery of the same payment callback must not cause multiple confirmations of the same Booking.

Classification: Explicit invariantSource: Section 4 — Payment.

INV-11 — Shipment eligibility

A Shipment can only be created for a confirmed Booking.

Classification: Explicit invariantSource: Section 4 — Shipment.

INV-12 — Capacity cannot be negative

Available capacity must not become negative as a result of successful reservations.

Classification: Derived implication of the explicit overbooking ruleSource: Section 4 — Voyage.

INV-13 — Cancelled Booking behavior

A Cancelled Booking cannot be modified or confirmed.

The challenge explicitly proposes this behavior as a suggested invariant and testing scenario, but does not define it as a confirmed business rule.

Classification: Provisional / suggested invariantSource: Section 11 — Suggested Invariants; Section 13 — Suggested Testing Scenarios.

5. Main Business Flow

The required happy-path process is:

Create Booking

Validate Agreement

Add Container Requests

Request Quotation

Calculate Price

Accept Quotation

Reserve Voyage Capacity

Process Payment or Validate Credit

Confirm Booking

Create Shipment

This ordering is a required business process sequence. It must not be interpreted as a single Aggregate boundary or a single transaction boundary.

For the required Create Booking vertical slice, Agreement validation is treated as part of the application use case before creation is committed, because the challenge explicitly suggests that Booking creation fails when the Agreement is inactive.

Source: Section 5 — Main Business Flow; Section 11 — Required Source Code; Section 13 — Suggested Testing Scenarios.

6. Eight Explicit Failure Scenarios

The design must address all eight scenarios defined by the challenge:

Agreement inactive or expiredThe Booking cannot proceed through an operation requiring an eligible Agreement.

Quotation expires before acceptanceThe current design treats acceptance of an already expired Quotation as rejected. Independently, the challenge explicitly states that an expired Quotation cannot be used to confirm a Booking.

Voyage capacity unavailableThe requested capacity reservation cannot succeed.

Concurrent reservation of the last capacityWhen two Bookings compete for the final available capacity, overbooking must be prevented.

Payment failureThe Booking must not be confirmed unless a valid settlement or credit outcome satisfies its confirmation requirements.

Duplicate payment callbackRepeated delivery must not create duplicate Booking confirmations.

Shipment creation failure after Booking confirmationThe required business outcome is not specified and therefore requires a documented assumption.

Booking cancellation after capacity reservationThe impact on reserved capacity and any payment or credit commitment must be defined.

Source: Section 5 — Failure Scenarios.

7. Critical Ambiguities

Only ambiguities that materially affect the domain model, the required vertical slice, or the main business flow are retained.

Active versus valid AgreementThe challenge uses both terms, but does not define the exact criteria or distinction.

Customer–Agreement ownershipThe challenge does not explicitly state that the Agreement referenced by a Booking must belong to the same Customer referenced by that Booking.

Draft Booking contentsThe Booking definition lists one or more Container Requests, while the main flow creates the Booking before Container Requests are added.

Quotation reference during Draft stateThe Booking definition includes a Quotation reference, while the main flow creates the Booking before quotation calculation.

Quotation validityExpiration is defined, but other criteria for a valid Quotation are not.

Accepted Quotation expirationIt is unclear whether a previously accepted Quotation remains commercially binding after the original expiration timestamp.

Capacity measurementThe challenge does not define how Container type, size, quantity, and weight consume Voyage capacity.

Capacity reservation lifetimeThe challenge does not state whether an unconfirmed capacity reservation expires automatically.

Payment failure outcomeThe effect of payment failure on reserved capacity and Booking status is unspecified.

Credit-based confirmationCredit reservation, consumption, restoration, and concurrency rules are undefined.

Cancellation policyPermitted cancellation states and financial consequences are undefined.

Shipment creation failureThe resulting Booking, capacity, payment, and operational states are undefined.

Booking completionThe condition for transitioning a Booking to Completed is not defined.

Container Request versus Physical ContainerTheir relationship and separate lifecycles are left for the candidate to decide.

8. Prioritized Open Business Questions

Priority 1 — Required to define confirmation and failure handling

What exact conditions make an Agreement active and valid for a Booking?

Must the Agreement referenced by a Booking belong to the same Customer referenced by the Booking?

Does accepting a Quotation create a binding commercial commitment that remains valid beyond the original expiration timestamp?

How is required Voyage capacity calculated from Container type, size, quantity, and weight?

Does a capacity reservation expire automatically, and if so, after how long?

What happens to reserved capacity when payment fails?

What exact conditions satisfy deferred-payment and credit-based confirmation?

What happens to the confirmed Booking when Shipment creation fails?

Which Booking states permit cancellation, and what happens to capacity, payment, and credit?

Priority 2 — Required to complete lifecycle behavior

Can a Draft Booking be created without Container Requests?

Is the Quotation reference optional until a Quotation has been calculated?

Which Booking changes invalidate an existing Quotation?

What event changes a Booking to Completed?

Are Container Requests and allocated Physical Containers distinct business concepts with separate lifecycles?

9. Accepted Assumptions

The following assumptions are accepted for the challenge solution unless clarified by business stakeholders.

A-01 — Incomplete Draft Booking

A Draft Booking may temporarily exist without Container Requests.

At least one Container Request becomes mandatory before quotation can be requested.

Status: AcceptedReason: Reconciles the Booking definition with the required main flow and explicit "before quotation" rule.

A-02 — Quotation reference is lifecycle-dependent

A Draft Booking may exist without a Quotation reference.

The reference becomes available only after a Quotation has been calculated or otherwise associated with the Booking.

Status: AcceptedReason: The required business flow creates the Booking before quotation request and calculation.

A-03 — Agreement belongs to the Booking Customer

The Agreement referenced by a Booking must belong to the same Customer referenced by the Booking.

Status: Accepted assumptionReason: The challenge defines an Agreement as commercial terms between the company and a Customer, while a Booking references both a Customer and an Agreement.

A-04 — Agreement restrictions apply

When an Agreement defines allowed routes or allowed Container types, the Booking must comply with those restrictions at the relevant business validation point.

Status: AcceptedReason: Gives business effect to the explicit Agreement terms.

A-05 — Agreement revalidation

The Agreement is revalidated before commercially binding Booking confirmation, not only during initial Booking processing.

Status: Accepted assumptionReason: An Agreement has a validity period and may become inactive while a Booking is in progress.

A-06 — Material changes invalidate Quotation

Changing a pricing input such as Agreement, origin, destination, Voyage, Container type, or Container quantity invalidates the current Quotation and requires repricing.

Status: Accepted assumptionReason: These values are explicit inputs to Quotation calculation.

A-07 — Capacity reservation is all-or-nothing

For the simplified challenge scope, the Booking must reserve sufficient capacity for all requested Containers; partial Booking confirmation is out of scope.

Status: Accepted for simplified scopeReason: The challenge defines Booking-level confirmation and does not describe partial confirmation.

A-08 — Cancellation releases unused capacity

Cancelling a Booking releases its reserved capacity when that capacity has not already been operationally consumed.

Status: Accepted compensation assumptionReason: Makes the required cancellation-after-reservation failure scenario coherent.

A-09 — Failed settlement prevents confirmation

A failed immediate Payment does not satisfy the Booking's confirmation requirements.

Whether a failed Payment may be retried as a new business attempt remains an open question.

Status: AcceptedReason: Directly follows the explicit payment-before-confirmation rule without inventing a business retry policy.

A-10 — Shipment failure does not automatically undo confirmation

If Shipment creation fails after Booking confirmation, the Booking remains Confirmed while the Shipment creation failure is treated as an unresolved post-confirmation condition.

The recovery mechanism is an architectural decision and is not defined as a business requirement here.

Status: Accepted assumptionReason: The required failure scenario explicitly occurs after Booking confirmation and does not specify automatic reversal.

A-11 — Container Request differs from Physical Container

A Container Request describes Customer demand, while a Physical Container represents an operational asset that may be allocated after confirmation.

Status: Accepted modeling assumptionReason: Their business meaning, identity, and lifecycle timing differ.

Deferred assumptions and decisions

Exact capacity unit or TEU-style calculation — Deferred

Automatic expiration of unconfirmed capacity reservations — Deferred / Open Question

Refund and cancellation fee policy — Deferred

Whether Shipment completion automatically completes the Booking — Deferred

Business retry policy after a failed Payment — Deferred / Open Question

Provisional / suggested rule

A Cancelled Booking cannot be modified or confirmed — Provisional, because it is explicitly suggested by the challenge but is not stated as a confirmed business definition.

Rejected assumptions

Quotation acceptance always overrides its expiration date — Rejected pending business confirmation

Every confirmed Booking always has exactly one Shipment — Rejected because cardinality is not specified

10. Concise Ubiquitous Language Glossary

Customer: An organization requesting transportation services.

Agreement: Commercial terms between the company and a specific Customer, potentially covering validity, payment, credit, discounts, routes, and Container types.

Eligible Agreement: An Agreement that is active and valid for use by a particular Booking. The exact business criteria remain unresolved.

Booking: A Customer's request to transport one or more Containers from an origin to a destination using a requested Voyage and applicable commercial terms.

Draft Booking: An early Booking state that may temporarily lack Container Requests and a Quotation reference under the accepted assumptions.

Container Request: The Customer's requested Container type, size, quantity, and weight to be transported.

Physical Container: An operational transportation asset that may be allocated after Booking confirmation.

Voyage: A scheduled transportation journey between an origin and destination with defined dates, status, and capacity.

Voyage Capacity: The transportation capacity available for reservation on a Voyage.

Capacity Reservation: An allocation of Voyage capacity to a Booking. Automatic expiration and exact lifetime are not defined by the challenge.

Quotation: A time-limited priced offer containing price, currency, price breakdown, and expiration date.

Quotation Acceptance: Customer acceptance of a currently valid Quotation. The effect of later expiration remains an open business question.

Payment: Settlement of the amount related to a Booking.

Technical Payment Retry: Re-execution of the same payment operation because of a technical failure; it must not result in duplicate charging.

Business Payment Retry: A new payment attempt after a failed business outcome. Whether this is allowed is not defined by the challenge.

Payment Requirements: Immediate-payment, deferred-payment, or credit conditions that must be satisfied before Booking confirmation.

Booking Confirmation: The business commitment made after the required Agreement, Quotation, Voyage capacity, and payment or credit conditions have been satisfied.

Shipment: Operational execution of a confirmed Booking.

Booking Cancellation: Termination of a Booking, potentially requiring release of reserved capacity and financial or credit consequences.

11. AI Review Decisions

The detailed AI-generated analysis was reviewed against the original challenge. The following candidate-owned corrections were applied.

Retained

Explicit business definitions and lifecycle states

Confirmed business rules and invariants

All eight required failure scenarios

Ambiguities affecting confirmation, capacity, payment, cancellation, Shipment creation, and the required Create Booking slice

Traceability to the original challenge sections

Reclassified

"Available capacity cannot be negative" remains a derived implication, not a separately stated requirement.

Main-flow ordering is a business process sequence, not an Aggregate invariant.

Physical Container allocation is an explicit capability, not a mandatory outcome.

Booking cancellation is a challenge-required business capability, not a standalone business requirement explicitly defined in the simplified business definitions.

Rejection of an already expired Quotation at acceptance is treated as a derived expected behavior from the explicit failure scenario.

"Cancelled Booking cannot be modified or confirmed" is treated as a provisional/suggested invariant, not a confirmed business rule.

Corrected

Draft Booking completeness was clarified: Container Requests and Quotation reference may be absent in Draft under documented assumptions.

Customer–Agreement ownership was added as an important ambiguity and accepted assumption.

Active Agreement and valid Agreement were combined into one eligibility rule while preserving the terminology ambiguity.

Automatic expiration of capacity reservations was removed from accepted assumptions and deferred as an open question.

Payment failure no longer implies that a business retry is supported; technical retry and business retry are distinguished.

Shipment recovery actions are intentionally excluded from business requirements and deferred to architecture/failure-handling design.

Rejected or deferred

Quotation acceptance always overrides expiration — rejected pending clarification.

Exactly one Shipment per Booking — rejected because cardinality is unspecified.

Exact capacity-unit model — deferred.

Refund policy and cancellation fees — deferred.

Shipment completion automatically completes Booking — deferred.

Business Payment retry policy — deferred.

Final classification vocabulary

Explicit: Directly stated in the challenge.

Derived implication: Logically required or strongly implied by an explicit rule.

Provisional / suggested invariant: Proposed by the challenge for implementation/testing but not confirmed as a business definition.

Assumption: Adopted temporarily to make the solution coherent.

Open question: Requires business clarification.

Deferred: Not necessary to decide for the current challenge scope.

Rejected: Not sufficiently supported by the challenge.