## AI-Assisted Requirements Analysis and Candidate Corrections

AI was used as an initial business-analysis assistant to extract explicit requirements, invariants, ambiguities, assumptions, and ubiquitous-language terms from the original challenge.

The generated analysis was not accepted without review. I compared the AI output against the original challenge and corrected several cases where the model either inferred more than the source supported or failed to identify an important ambiguity.

### 1. Draft Booking completeness

**AI suggestion:**
The initial analysis treated the Booking definition as requiring Container Requests and a Quotation reference as part of the Booking model.

**Problem identified:**
This conflicted with the required business flow, where the Booking is created first, Container Requests are added later, and the Quotation is calculated afterwards.

**Candidate correction:**
I introduced a lifecycle-dependent interpretation: a Draft Booking may temporarily exist without Container Requests or a Quotation reference. At least one Container Request becomes mandatory before quotation is requested, and the Quotation reference is assigned later in the lifecycle.

---

### 2. Customer–Agreement relationship

**AI omission:**
The initial analysis did not explicitly address whether the Agreement referenced by a Booking must belong to the same Customer.

**Problem identified:**
Without this rule, a Booking could theoretically reference Customer A while using an Agreement belonging to Customer B.

**Candidate correction:**
I documented this as an ambiguity and adopted the assumption that the Agreement used by a Booking must belong to the same Customer referenced by the Booking.

---

### 3. Active Agreement versus Valid Agreement

**AI suggestion:**
The initial analysis modeled "active Agreement" and "valid Agreement" as separate invariants.

**Problem identified:**
The challenge uses both terms but does not define their exact distinction. Treating them as independent confirmed rules would invent business semantics.

**Candidate correction:**
I combined them into the concept of an **Eligible Agreement**: an Agreement must be active and valid for the Booking, while the precise distinction between "active" and "valid" remains an open business question.

---

### 4. Capacity Reservation expiration

**AI suggestion:**
The initial analysis assumed that an unconfirmed Capacity Reservation automatically expires after a defined period.

**Problem identified:**
This is a reasonable production concern, but the challenge does not specify reservation expiration or a reservation TTL. Accepting it prematurely would introduce additional concepts such as expiration events, timers, and recovery behavior that are not required by the challenge.

**Candidate correction:**
I moved Capacity Reservation expiration from an accepted assumption to a **Deferred / Open Question**.

---

### 5. Technical Payment Retry versus Business Payment Retry

**AI suggestion:**
The initial analysis implied that after a failed Payment, the Customer could retry payment.

**Problem identified:**
The challenge only states that a **technical retry** must not charge the Customer twice. It does not state that a new business payment attempt is permitted after a Payment reaches Failed status.

**Candidate correction:**
I separated the concepts:

* **Technical Retry:** re-execution of the same payment operation because of a technical failure; it must be idempotent.
* **Business Retry:** a new payment attempt following a failed business outcome; whether this is allowed remains an open question.

---

### 6. Expired Quotation acceptance

**AI suggestion:**
The initial analysis treated "an expired Quotation cannot be accepted" as an explicit business rule.

**Problem identified:**
The challenge explicitly states that an expired Quotation cannot be used to confirm a Booking and separately lists "Quotation expires before acceptance" as a failure scenario. It does not directly state the acceptance rule.

**Candidate correction:**
I retained rejection of an expired Quotation at acceptance as a **derived expected behavior**, rather than presenting it as an explicit requirement.

---

### 7. Cancelled Booking immutability

**AI suggestion:**
One version of the analysis rejected the statement that a Cancelled Booking cannot be modified or confirmed because it was not part of the core business definitions.

**Problem identified:**
The challenge explicitly presents this behavior as a suggested invariant and also proposes "Cancelled Booking cannot be modified" as a testing scenario.

**Candidate correction:**
Instead of either promoting it to a confirmed requirement or rejecting it entirely, I classified it as a **Provisional / Suggested Invariant**.

---

### 8. Booking Cancellation classification

**AI suggestion:**
Booking cancellation was initially classified as a normal explicit business requirement.

**Problem identified:**
Cancellation is primarily established through the Booking lifecycle, a required failure scenario, and the mandatory Event Storming scope rather than through a standalone business-definition statement.

**Candidate correction:**
I classified Booking cancellation as a **Challenge-required business capability**.

---

### 9. Shipment creation failure

**AI suggestion:**
The AI analysis began to introduce recovery behavior such as retry or operational intervention as if it were part of the business requirements.

**Problem identified:**
The challenge only requires the design to handle Shipment creation failure after Booking confirmation. The recovery mechanism is an architectural decision.

**Candidate correction:**
I adopted only the documented assumption that Shipment creation failure does not automatically reverse Booking confirmation. Retry, messaging, dead-letter handling, and manual intervention were deferred to architecture and failure-handling design.

---

### 10. Shipment cardinality

**AI suggestion:**
The initial analysis proposed one Shipment per confirmed Booking as a simplifying assumption.

**Problem identified:**
The challenge does not define Shipment cardinality, and the Create Booking vertical slice does not require this decision.

**Candidate correction:**
I rejected the assumption and left Shipment cardinality unresolved.

---

## Candidate-Owned Decisions

The final requirements analysis therefore distinguishes between:

* Explicit requirements from the challenge
* Derived implications
* Provisional or suggested invariants
* Candidate-approved assumptions
* Open business questions
* Deferred decisions
* Rejected AI assumptions

AI was used to accelerate discovery and challenge the analysis, but the final classifications, accepted assumptions, rejected suggestions, and domain interpretations remained candidate-owned decisions.

















## Event Storming

AI was used to generate an initial Big Picture Event Storming model from:

1. The original Backend Architecture Challenge
2. The candidate-approved `requirements-analysis.md`

The AI-generated model was reviewed manually against both sources before being accepted.

The review focused on preventing assumptions, implementation concerns, and premature architectural decisions from being represented as confirmed business behavior.

### Candidate Corrections to the AI-Generated Event Storming

#### 1. Create Booking and Agreement Validation Ordering

**Initial AI suggestion**

The initial model represented the flow as:

`CreateBooking`
→ `BookingCreated`
→ `ValidateAgreement`
→ `AgreementValidated`

**Problem identified**

This was inconsistent with the challenge's expected behavior that Booking creation fails when the Agreement is inactive.

Publishing `BookingCreated` before Agreement eligibility had been validated would imply that a Booking already exists even when creation should fail.

**Candidate correction**

I interpreted `CreateBooking` as the Customer's intent and changed the creation flow to:

`CreateBooking`
→ `ValidateAgreement`

then either:

`AgreementValidationFailed`
→ creation rejected
→ no `BookingCreated`

or:

`AgreementValidated`
→ `BookingCreated`

This sequencing decision was kept separate from persistence or transaction-boundary decisions.

---

#### 2. Creation Validation Was Incorrectly Modelled as a Policy

**Initial AI suggestion**

The AI introduced policies similar to:

`CreateBooking`
→ `ValidateAgreement`

and:

`AgreementValidated`
→ `BookingCreated`

**Problem identified**

The Event Storming model defines a Policy as:

`When [Event], then [Command]`

The first relationship is Command → Command and the second is Event → Event, so neither is a true Event Storming Policy.

**Candidate correction**

I removed these entries from the Policy catalogue and represented the sequence separately as a creation-validation / command-handling sequence.

This distinction prevents application command handling from being incorrectly represented as reactive domain policy.

---

#### 3. Artificial Quotation Expiration Command

**Initial AI suggestion**

The first Event Storming draft introduced:

`ExpireQuotation`
→ `QuotationExpired`

**Problem identified**

The challenge defines a Quotation expiration date and a failure scenario where expiration occurs before acceptance, but it does not define a business command called `ExpireQuotation`.

Introducing such a command would invent behavior not present in the requirements.

**Candidate correction**

I removed `ExpireQuotation`.

Quotation expiration is represented as either:

- time passing and producing the business fact `QuotationExpired`, or
- a validity check performed when `AcceptQuotation` is handled.

No scheduler or expiration mechanism is assumed at the Event Storming stage.

---

#### 4. Deferred Payment Was Incorrectly Combined with Credit

**Initial AI suggestion**

The initial flow routed deferred-payment and credit-based arrangements through:

`ValidateCredit`

**Problem identified**

The challenge explicitly identifies three different commercial arrangements:

- Immediate payment
- Deferred payment
- Credit-based confirmation

Deferred payment is therefore not necessarily equivalent to credit-based confirmation.

**Candidate correction**

I separated the flow into three branches:

Immediate payment:

`CapacityReserved`
→ `InitiatePayment`
→ `PaymentSucceeded`

Credit-based confirmation:

`CapacityReserved`
→ `ValidateCredit`
→ `CreditApproved`

Deferred payment:

`CapacityReserved`
→ unresolved business branch

The exact condition that satisfies deferred-payment requirements remains an open question.

No command, event, decision owner, or Policy was invented for that unresolved branch.

---

#### 5. Deferred Payment Was Incorrectly Represented as a Policy

**Initial AI suggestion**

A later revision introduced a policy equivalent to:

When `CapacityReserved` and deferred payment applies,
then no command is asserted.

**Problem identified**

A Policy must produce a Command.

A branch whose behavior is unknown cannot be represented as a Policy whose result is "no command".

**Candidate correction**

I removed that entry from the Policy catalogue and represented deferred payment as an explicit unresolved branch terminating at the corresponding business hotspot.

---

#### 6. Booking Cancellation Classification

**Initial AI suggestion**

Booking cancellation was classified as a normal explicit business requirement.

**Problem identified**

The reviewed requirements analysis classified it more precisely as a challenge-required capability because cancellation is established through the Booking lifecycle, required Event Storming scope, and failure scenario rather than as a standalone simplified business definition.

**Candidate correction**

I introduced a separate classification marker:

`C = Challenge-required capability`

and retained Booking cancellation using this classification.

---

#### 7. Premature Context Map Relationship

**Initial AI suggestion**

The AI described Pricing as having a downstream Conformist relationship with other contexts.

**Problem identified**

Context Map relationships had not yet been analysed.

Assigning patterns such as Conformist at the Event Storming stage would prematurely turn discovery observations into architecture decisions.

**Candidate correction**

I removed the Context Map pattern and retained only the observation that Pricing requires business information originating from several candidate contexts.

The actual integration relationship is deferred to Context Mapping.

---

#### 8. Shared Terminology Was Treated as a Shared Model

**Initial AI suggestion**

The initial model suggested that `Container Type` had the same meaning everywhere.

**Problem identified**

A shared business term does not necessarily imply identical domain semantics or identical models in different Bounded Contexts.

For example, Container Type may represent:

- an allowed equipment category in Agreement,
- requested equipment in Booking,
- a pricing input in Pricing,
- a capacity-consumption dimension in Voyage Capacity.

**Candidate correction**

I retained the shared terminology but explicitly deferred the decision about whether the same representation or model should be shared across contexts.

No Shared Kernel was introduced.

---

#### 9. Duplicate Payment Callback Outcome

**Initial AI suggestion**

`DuplicatePaymentCallbackIgnored` was initially represented as a Domain Event.

**Problem identified**

The important business requirements are that:

- a technical retry must not charge the Customer twice;
- duplicate callbacks must not confirm the Booking twice.

Whether an ignored duplicate callback deserves to become a persisted or published Domain Event is an implementation/design decision.

**Candidate correction**

I retained `DuplicatePaymentCallbackIgnored` only as a derived processing outcome for explaining the failure flow.

It is explicitly not considered a required Domain or Integration Event.

---

#### 10. Capacity Release After Payment Failure

**AI possibility reviewed**

A natural compensation proposed during analysis was:

`PaymentFailed`
→ `ReleaseCapacity`

**Candidate decision**

I did not promote this to business behavior.

The challenge does not specify what happens to reserved Voyage capacity after Payment failure.

Therefore:

`PaymentFailed`
→ Booking cannot be confirmed

is retained, while:

`What happens to the reserved capacity?`

remains an explicit hotspot.

This prevents a plausible compensation strategy from becoming an invented business rule.

---

#### 11. Capacity Reservation Expiration

**AI suggestion**

Automatic expiration of unconfirmed capacity reservations was considered as a reasonable behavior.

**Candidate decision**

I did not include an expiration policy because the challenge does not define a capacity-reservation lifetime.

Reservation expiration remains an open business question rather than an accepted Event Storming flow.

---

#### 12. Shipment Creation Failure

**Initial AI interpretation**

Some generated reasoning suggested retry, manual intervention, or a direct return path from Shipment failure into Booking.

**Problem identified**

The requirements only support the accepted assumption that Shipment creation failure after confirmation does not automatically undo Booking confirmation.

The recovery mechanism is not a confirmed business rule.

**Candidate correction**

The final model states:

`ShipmentCreationFailed`
→ Booking remains `Confirmed`

while questions such as:

- how the failure is communicated,
- whether a coordinating process reacts,
- how retries work,
- whether manual intervention exists,

are deferred to the architecture and reliability design.

---

#### 13. Candidate Bounded Contexts and Aggregates

**AI suggestion**

The Event Storming output identified possible decision owners and language boundaries such as:

- Customer
- Commercial Agreement
- Booking
- Pricing & Quotation
- Voyage & Capacity
- Payment & Settlement
- Shipment / Operational Execution
- Equipment / Physical Container

**Candidate decision**

I retained these only as:

- Candidate Aggregates
- Candidate Bounded Contexts

No candidate was promoted to a final Aggregate, Bounded Context, module, service, database, or deployment boundary during Event Storming.

Final boundaries are intentionally deferred to the Domain Design phase.

---

### Decisions Intentionally Left Open

The Event Storming review deliberately did not resolve several business questions that were unsupported by the challenge:

- exact Agreement eligibility criteria;
- which validations are creation-blocking versus revalidated later;
- whether an accepted Quotation remains valid after its expiration time;
- capacity-consumption calculation;
- capacity-reservation lifetime;
- reserved-capacity behavior after Payment failure;
- deferred-payment satisfaction rules;
- business Payment retry;
- Booking cancellation states and financial consequences;
- Shipment failure recovery;
- Shipment cardinality;
- Booking completion trigger;
- final relationship between Container Request and Physical Container.

These remain visible as hotspots rather than being silently resolved by AI.

---

### Outcome

AI accelerated the Event Storming discovery process by generating candidate Commands, Events, Policies, failure flows, decision owners, Bounded Context observations, and Mermaid diagrams.

However, the generated model was treated as a draft.

I manually reviewed the model against the original challenge and the approved requirements analysis, rejected unsupported behavior, corrected Event Storming semantics, preserved unresolved business questions, and prevented candidate domain boundaries from becoming premature architecture decisions.

The final Event Storming classifications and modelling decisions therefore remain candidate-owned.