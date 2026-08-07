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

## AI-Assisted Domain Design and Candidate Corrections

AI was used to transform the reviewed Requirements Analysis and Event Storming outputs into an initial Domain Design containing:

- candidate Subdomains;
- proposed Bounded Contexts;
- candidate Aggregates and Aggregate Roots;
- Value Objects;
- invariants;
- data ownership;
- logical transaction boundaries.

The AI-generated design was treated as a proposal rather than an authoritative model.

I reviewed each proposed boundary against the original challenge, the approved requirements analysis, and the Event Storming results. The review focused especially on preventing business nouns or Event Storming decision owners from being promoted automatically into Aggregates or architectural boundaries.

### 1. Agreement Was Promoted Too Quickly to an Aggregate Root

**Initial AI suggestion**

The initial Domain Design treated `Agreement` as a definite Aggregate Root.

**Problem identified**

Agreement clearly owns commercial terms and the eligibility decision:

> Is this Agreement eligible for this Booking?

However, the supplied challenge does not describe a meaningful Agreement state-changing lifecycle such as creation, amendment, activation, suspension, or concurrent consistency rules.

Being the authority for a business decision is not by itself sufficient evidence that a concept must be an Aggregate Root.

**Candidate correction**

I changed the classification to:

`Agreement = Candidate Aggregate Root / domain decision model`

Commercial Relationship remains authoritative for Agreement eligibility, but final Aggregate Root status remains provisional until state-changing consistency requirements justify it.

---

### 2. VoyageCapacity Was Introduced as a Separate Aggregate Too Early

**Initial AI suggestion**

The AI initially modelled `VoyageCapacity` as the natural Aggregate Root responsible for capacity reservations.

**Problem identified**

The original challenge explicitly defines `total capacity` and `available capacity` as properties of `Voyage`.

Creating a separate `VoyageCapacity` Aggregate would therefore introduce an additional model boundary that was not yet supported by the requirements.

**Candidate correction**

I compared two designs explicitly:

**Option A**
`Voyage` owns schedule, status, total capacity, available capacity, and Capacity Reservations.

**Option B**
`VoyageCapacity` becomes a separate Aggregate referencing `VoyageId`.

I selected:

`Voyage = provisionally preferred Aggregate Root`

because it is the smallest model directly supported by the challenge.

`VoyageCapacity` remains a possible future Aggregate if an independently managed capacity lifecycle later emerges.

The important invariant remains independent of the name:

`AvailableCapacity >= 0`

and exactly one consistency boundary must protect the no-overbooking rule.

---

### 3. Payment Callback Identity Was Mixed with the Domain Model

**Initial AI suggestion**

Some generated Payment designs proposed storing callback identifiers, idempotency keys, or processed-message identities directly as part of Payment domain state.

**Problem identified**

The business requirement is:

- technical retry must not double-charge;
- duplicate callbacks must not cause duplicate Booking confirmation.

How an external duplicate delivery is technically identified is an architecture concern.

Callback IDs, Inbox records, idempotency keys, or processed-message tables are possible implementation mechanisms, but they are not automatically Domain concepts.

**Candidate correction**

I separated the responsibilities.

**Domain responsibility**

`one settlement obligation -> at most one successful settlement outcome`

**Architecture responsibility**

detecting and suppressing duplicate external delivery.

The Payment Aggregate therefore does not require external callback identity as Domain state.

---

### 4. ContainerRequest Was Treated Too Strongly as an Entity

**AI possibility reviewed**

Because a Booking contains one or more Container Requests, an Entity model was considered.

**Problem identified**

The challenge does not provide:

- stable Container Request identity;
- an independent lifecycle;
- individual status;
- individual acceptance or rejection;
- independently addressable modification.

Creating an Entity without those requirements would add modelling complexity without protecting an actual invariant.

**Candidate correction**

I classified:

`ContainerRequest = PROVISIONAL Value Object inside Booking`

It can later become an Entity if independent identity or lifecycle behavior appears.

It is not promoted to an independent Aggregate.

---

### 5. Booking Was at Risk of Becoming the Owner of the Entire Workflow

**Initial AI tendency**

Because Booking is central to the required business flow, some generated descriptions implicitly positioned Booking as the owner or orchestrator of Agreement, Quotation, Capacity, Payment, and Shipment decisions.

**Problem identified**

Booking is the central commercial commitment lifecycle, but the reviewed Domain Design establishes separate decision authorities:

- Commercial Relationship owns Agreement eligibility;
- Pricing & Quotation owns Quotation validity;
- Voyage & Capacity owns capacity reservation;
- Payment & Settlement owns settlement outcome;
- Shipment Execution owns operational Shipment lifecycle.

Making Booking the owner of all those decisions would collapse the Bounded Context boundaries discovered during Event Storming.

**Candidate correction**

I retained Booking as the central commercial commitment Aggregate but explicitly stated that it does not own the end-to-end coordination mechanism.

The required flow:

`AcceptQuotation -> ReserveCapacity -> ProcessPayment / ValidateCredit -> ConfirmBooking -> CreateShipment`

crosses multiple consistency boundaries.

It is therefore:

- not one Aggregate;
- not one transaction.

How that workflow is coordinated was deliberately deferred to the Architecture phase.

---

### 6. Cross-Aggregate Preconditions Were Initially Described as Shared Transactions

**AI tendency reviewed**

Some generated reasoning made operations such as `ConfirmBooking` or `CreateShipment` sound as if all related Aggregates had to be loaded and validated inside the same transaction.

**Problem identified**

This would conflict with the identified Aggregate boundaries and would make later module/service extraction significantly harder.

**Candidate correction**

I distinguished between:

- authoritative external evidence or preconditions;
- the local Aggregate consistency boundary.

For example:

`CreateShipment`

requires authoritative evidence that Booking is Confirmed, but the Shipment Aggregate owns only its own creation transaction.

Similarly, Booking confirmation consumes authoritative results from Commercial, Pricing, Voyage, and Payment without making those models part of the Booking Aggregate transaction.

---

### Domain Design Outcome

The AI-generated Domain Design was therefore used as a structured proposal.

The candidate retained responsibility for:

- deciding which Bounded Contexts survived Event Storming;
- deciding which business concepts justified Aggregate boundaries;
- rejecting noun-driven Aggregate modelling;
- separating Domain invariants from technical reliability mechanisms;
- preserving unresolved business hotspots;
- defining logical consistency and transaction boundaries.

The resulting important decisions include:

- Booking = Aggregate Root;
- Agreement = Candidate Aggregate Root / domain decision model;
- Quotation = recommended Aggregate Root;
- Voyage = provisionally preferred Aggregate Root;
- ContainerRequest = provisional Value Object;
- Payment = Candidate Aggregate Root;
- Shipment = Candidate Aggregate Root;
- Physical Container remains deferred;
- end-to-end Booking fulfilment is neither one Aggregate nor one transaction.

---

## AI-Assisted Architecture Design and Candidate Corrections

After the Domain Design was reviewed, AI was used to help evaluate and document the implementation architecture.

The candidate selected the following architecture direction:

- **Modular Monolith**
- **DDD**
- **Lightweight Hexagonal Architecture inside business modules**
- **Microservice-ready, not Microservice-first**

AI was used to challenge, document, and refine that decision rather than choose the architecture autonomously.

### 1. Modular Monolith Was a Candidate-Owned Architecture Decision

**Candidate decision**

I selected a Modular Monolith rather than Microservices.

The reviewed domain already contains meaningful boundaries, but the challenge provides no strong evidence requiring:

- independent deployment;
- independent scaling;
- separate team ownership;
- runtime fault isolation;
- different technology stacks;
- independently operated services.

**AI-assisted evaluation**

AI was asked to evaluate the decision against the challenge rather than simply agree with it.

The review identified that Microservices would introduce additional distributed-system concerns such as:

- network failures;
- eventual consistency;
- distributed messaging;
- observability complexity;
- deployment complexity;
- more difficult local testing.

Those costs were not justified by the current requirements.

**Candidate conclusion**

The selected principle became:

> Microservice-ready, not Microservice-first.

Microservices remain a future extraction option when operational or organizational evidence justifies them.

---

### 2. Hexagonal Architecture Was Initially at Risk of Becoming Ceremonial

**Architecture concern**

Applying Hexagonal Architecture mechanically could introduce excessive Ports, adapters, interfaces, services, factories, and abstraction layers.

That would conflict with the challenge's preference for engineering judgement rather than unnecessary complexity.

**Candidate correction**

I selected a **Lightweight Hexagonal Architecture**.

The following rule was adopted:

An abstraction must satisfy at least one of:

1. Protect the Domain from technology.
2. Express a meaningful module or Bounded Context boundary.
3. Provide meaningful testability.

Otherwise the abstraction should not exist.

This allows Domain code to remain independent from ASP.NET Core, EF Core, PostgreSQL, messaging libraries, payment SDKs, and external APIs without introducing ceremonial layering.

---

### 3. Microservice-Ready Was Explicitly Separated from Distributed Infrastructure

**AI risk identified**

The term `microservice-ready` can easily lead to prematurely introducing:

- one database per module;
- Kafka between internal modules;
- network APIs between modules;
- distributed transactions;
- infrastructure intended for services that do not yet exist.

**Candidate correction**

I defined microservice readiness as **boundary discipline**, not runtime distribution.

The architecture therefore requires:

- module-owned Domain Models;
- explicit cross-module contracts;
- no shared ORM entities;
- no uncontrolled cross-module persistence access;
- references through IDs or contract data;
- local Aggregate transactions;
- controlled module dependencies.

It does not require distributed infrastructure now.

---

### 4. Bounded Contexts Were Not Automatically Converted into Modules

**Initial architectural possibility**

The reviewed Domain Design contains six main Bounded Contexts, making a one-to-one module mapping an obvious first proposal.

**Problem identified**

A Bounded Context does not automatically equal a Module, just as it does not automatically equal a Microservice.

A mechanical mapping would repeat the same modelling mistake the challenge explicitly warns against.

**Candidate review**

Each proposed module was evaluated using:

- cohesion;
- lifecycle;
- domain ownership;
- invariant ownership;
- dependency control;
- future extraction value.

The final candidate mapping is:

- Commercial Relationship -> Commercial Module
- Booking -> Booking Module
- Pricing & Quotation -> Pricing Module
- Voyage & Capacity -> Voyage Module
- Payment & Settlement -> Payment Module
- Shipment Execution -> Shipment Module

The mapping is currently close to one-to-one because each boundary has sufficient cohesion and independent decision authority, not because a general rule requires every Bounded Context to become a Module.

---

### 5. Host Was Initially Drawn Too Much Like an Orchestrator

**Initial AI-generated diagram**

The first High-Level Architecture diagram connected the ASP.NET Core Host directly to every module Application layer.

**Problem identified**

Although technically possible as composition wiring, the diagram visually suggested that the Host could be responsible for coordinating the business workflow.

That would conflict with its intended technical role.

**Candidate correction**

The Host was redefined and redrawn as responsible only for:

- startup;
- composition root wiring;
- HTTP hosting;
- runtime configuration.

The revised diagram connects the Host conceptually to module entry boundaries.

Cross-module business coordination remains a separate architectural decision.

---

### 6. Public Contracts Were Initially Too Data-Oriented

**Initial AI suggestion**

Some module contracts were described as generic queries such as:

- Agreement term lookup;
- Booking state query;
- Payment status lookup;
- Shipment status lookup.

**Problem identified**

This risks turning modules into shared-data providers and exposes more of their internal model than consumers actually need.

That weakens information hiding and future extraction capability.

**Candidate correction**

I refined the contract language toward business capabilities and authoritative outcomes, for example:

- Agreement eligibility result;
- Quotation calculation result;
- Capacity reservation result;
- Settlement outcome;
- confirmed-Booking evidence;
- Shipment creation outcome.

Contracts should expose what another module needs to make a business decision, not provide generic access to internal Domain state.

Concrete DTOs, interfaces, transport protocols, and sync/async choices remain deferred.

---

### 7. Commercial Responsibility Was Temporarily Overstated

**AI-generated module description**

One draft described the Commercial module as exposing a general:

`commercial payment or credit terms decision`

**Problem identified**

This wording implicitly resolved business questions that are still open:

- H-09a — what selects immediate, deferred, or credit-based confirmation and where does that decision live?
- H-17 — where credit reservation, consumption, restoration, and concurrency belong.

**Candidate correction**

The contract was narrowed to:

`commercial payment / credit terms result where supported by the Agreement model`

Commercial remains authoritative for Agreement terms without being prematurely assigned ownership of all payment-arrangement or credit decisions.

---

### 8. Quotation Classification Drifted During Architecture Generation

**AI-generated inconsistency**

During Module design, one revision referred to:

`Quotation as candidate Aggregate Root`

even though the approved Domain Design had already classified it as:

`Quotation as recommended Aggregate Root`

**Problem identified**

Architecture documentation must consume approved Domain Design decisions rather than silently change them.

**Candidate correction**

The Module description was corrected back to:

`Quotation as recommended Aggregate Root`

This was a small wording correction but an important example of validating later AI output against earlier candidate-approved decisions.

---

### Architecture Design Outcome

AI accelerated the documentation of architectural alternatives, module responsibilities, isolation rules, contracts, and diagrams.

However, the candidate retained ownership of the important architectural decisions:

- Modular Monolith instead of Microservices;
- Lightweight rather than ceremonial Hexagonal Architecture;
- microservice readiness through boundary discipline rather than distributed infrastructure;
- six business modules only after evaluating their cohesion;
- Host as technical composition rather than business orchestration;
- capability-oriented cross-module contracts;
- preservation of unresolved Domain hotspots;
- no premature decision on communication style, Process Manager, Saga, messaging, database strategy, or deployment topology.

At this stage, the architecture intentionally leaves the following decisions for subsequent analysis:

- Context Map relationships;
- synchronous versus asynchronous interaction;
- cross-module workflow coordination;
- Process Manager or Saga necessity;
- failure handling;
- reliability mechanisms;
- Outbox / Inbox;
- messaging technology, if any;
- persistence and schema strategy.

The architecture remains candidate-owned, with AI acting as an analysis and drafting accelerator rather than the architectural decision maker.



## AI-Assisted Booking Sequence and Process Coordination Review

AI was used to produce an initial architecture for coordinating the required Booking fulfilment sequence:

`AcceptQuotation -> ReserveCapacity -> ProcessPayment / ValidateCredit -> ConfirmBooking -> CreateShipment`

The generated sequence was reviewed against the approved Domain Design, Context Map, Event Storming model, and unresolved business hotspots.

The main review objective was to prevent cross-context workflow coordination from leaking into individual Domain Models or from silently resolving business questions that remained open.

### 1. Direct Module Chaining Was Rejected

**AI-assisted option reviewed**

One possible implementation shape was a direct workflow chain:

`Pricing -> Voyage -> Payment -> Booking -> Shipment`

**Problem identified**

Although this appears simple, it would cause each module to know which business step comes next.

For example:

- Pricing would need to know that capacity reservation follows Quotation acceptance;
- Voyage would need to know that Payment follows successful reservation;
- Payment would need to know that Booking confirmation follows successful settlement;
- Booking could become responsible for initiating Shipment creation.

This would distribute end-to-end process knowledge across multiple modules and weaken the domain boundaries established earlier.

It would also make failure handling, retries, workflow visibility, and future module extraction harder.

**Candidate decision**

I rejected direct module-to-module workflow chaining.

Each Bounded Context remains responsible only for its own authoritative decision.

Cross-context workflow progression is coordinated separately.

---

### 2. Explicit Process Manager Selected

**AI-assisted option reviewed**

AI compared direct chaining with an explicit Application-level Process Manager.

**Candidate decision**

I selected:

`BookingFulfilmentProcessManager`

as an Application-level coordinator inside the Booking Module.

The Process Manager is not:

- an Aggregate;
- an Entity;
- a Bounded Context;
- a new business module;
- an owner of the business rules implemented by the participating contexts.

Its responsibility is only to coordinate the process.

It may:

- track or derive workflow progress;
- correlate Booking and authoritative outcomes;
- determine which process step comes next;
- invoke explicit module capabilities;
- stop or wait when the workflow cannot progress.

It must not:

- calculate a Quotation;
- determine Agreement eligibility;
- mutate Voyage capacity;
- determine Payment success;
- bypass Booking invariants;
- create Shipment state directly.

**Candidate rationale**

The Process Manager is placed in the Booking Application layer because the workflow exists to advance the Booking commercial commitment.

This does not mean Booking owns the other domains.

The authoritative decisions remain distributed:

- Pricing & Quotation owns Quotation acceptance;
- Voyage & Capacity owns capacity reservation;
- Commercial Relationship owns Agreement and commercial terms;
- Payment & Settlement owns settlement outcome;
- Booking owns confirmation;
- Shipment Execution owns Shipment creation.

The Process Manager coordinates those decisions without absorbing them.

---

### 3. Aggregate Transaction Boundaries Were Preserved

**AI-assisted design**

The workflow initially appeared as one continuous sequence.

**Candidate review**

I explicitly verified that a continuous sequence diagram must not imply one technical transaction.

Each state-changing Aggregate decision has its own local transaction boundary:

`Quotation acceptance transaction`
→ commit

`Capacity reservation transaction`
→ commit

`Payment / settlement transaction`
→ commit

`Booking confirmation transaction`
→ commit

`Shipment creation transaction`
→ commit

**Candidate decision**

The end-to-end fulfilment process is not one database transaction.

No distributed transaction or two-phase commit was introduced.

The Process Manager coordinates already committed authoritative outcomes rather than extending one transaction across several Aggregates.

---

### 4. Failure Branches Initially Fell Through into the Happy Path

**Initial AI-generated sequence**

The first sequence diagram represented alternatives such as:

- `CapacityReservationRejected`
- `PaymentFailed`
- unresolved Deferred Payment

but after the alternative block, the diagram still continued to:

`ConfirmBooking`

**Problem identified**

This made the visual model inconsistent with the business invariants.

For example:

`CapacityReservationRejected`
must not be followed by Payment processing or Booking confirmation.

Similarly:

`PaymentFailed`
must not be followed by Booking confirmation.

An unresolved Deferred Payment condition must not silently continue into confirmation either.

**Candidate correction**

I changed the sequence to introduce explicit stop or wait points.

The corrected behavior is:

`CapacityReservationRejected`
→ stop fulfilment
→ no Payment
→ no `ConfirmBooking`

`PaymentFailed`
→ stop fulfilment
→ no `ConfirmBooking`

`Deferred-payment requirement unresolved`
→ wait / stop
→ no `ConfirmBooking`

`Booking cannot confirm`
→ stop
→ no Shipment creation

This correction ensured that failure branches cannot accidentally fall through into the successful path.

---

### 5. Credit Ownership Was Assigned Too Early

**Initial AI-generated sequence**

One revision represented the credit branch as:

`Process Manager`
→ `Commercial Relationship`
→ `ValidateCredit`
→ `CreditApproved`

**Problem identified**

This implicitly made Commercial Relationship the definite owner of credit approval and the wider credit lifecycle.

However, hotspot H-17 explicitly leaves unresolved questions about:

- credit reservation;
- credit consumption;
- restoration;
- concurrency;
- final ownership of those responsibilities.

The reviewed Domain Design only safely establishes that Commercial Relationship may own Agreement credit terms and related commercial evidence.

**Candidate correction**

I narrowed the interaction.

Commercial Relationship may provide:

- Agreement credit terms;
- commercial credit evidence already supported by the Agreement model.

The fulfilment workflow may proceed only when authoritative `CreditApproved` evidence exists.

The exact owner of that approval and the wider credit lifecycle remains unresolved under H-17.

I did not introduce:

- a Credit Aggregate;
- a Credit Module;
- a new Credit Bounded Context.

---

### 6. Deferred Payment Was Intentionally Kept Unresolved

**AI pressure reviewed**

A complete sequence diagram naturally encourages filling every branch with a command and successful outcome.

**Problem identified**

The challenge identifies Deferred Payment as an allowed commercial arrangement but does not define the exact condition that satisfies it.

Inventing a command such as:

`ApproveDeferredPayment`

or an event such as:

`DeferredPaymentApproved`

would create unsupported business behavior.

**Candidate decision**

I left the branch explicitly unresolved:

`Deferred-payment condition`
→ `H-09b`

The Process Manager stops or waits until authoritative business evidence exists.

No artificial Domain Event, Aggregate, or approval rule was introduced.

---

### 7. Shipment Creation Was Kept Outside Booking Confirmation

**Architecture possibility reviewed**

Because Shipment creation immediately follows Booking confirmation in the required flow, it could be tempting to create Shipment within the Booking confirmation transaction.

**Problem identified**

Booking and Shipment belong to different Bounded Contexts and different Aggregate consistency boundaries.

Combining them would incorrectly turn:

`ConfirmBooking -> CreateShipment`

into one atomic transaction.

It would also conflict with the accepted assumption that Shipment creation failure does not automatically reverse Booking confirmation.

**Candidate decision**

The sequence remains:

`Booking transaction commits`
→ `BookingConfirmed`
→ Process Manager advances
→ `CreateShipment`
→ separate Shipment transaction

If Shipment creation fails:

`ShipmentCreationFailed`

but Booking remains:

`Confirmed`

under A-10.

Recovery is intentionally deferred to the Consistency and Failure Handling design.

---

### 8. Sync / Async Transport Was Deliberately Deferred

**AI-assisted consideration**

The workflow naturally raises questions about whether each interaction should use:

- synchronous calls;
- asynchronous events;
- HTTP;
- messaging;
- a broker.

**Candidate decision**

I separated logical dependency from transport mechanism.

For example:

Capacity reservation must produce an authoritative outcome before Booking confirmation may proceed.

That requirement does not automatically imply synchronous HTTP communication.

Likewise, Payment may complete later through an external provider, but that does not automatically justify Kafka.

Therefore Section 6 defines:

- required authoritative outcomes;
- process ordering;
- transaction boundaries;
- stop/wait conditions;

while concrete communication and reliability mechanisms remain deferred to later architecture sections.

---

### Booking Sequence Review Outcome

AI was useful for comparing workflow-coordination alternatives and generating the initial sequence model, but the final process architecture remained candidate-owned.

The final reviewed decisions are:

- direct module-to-module workflow chaining is rejected;
- `BookingFulfilmentProcessManager` coordinates the cross-context process;
- the Process Manager lives in the Booking Application layer;
- it coordinates but does not own participating Domain decisions;
- every Aggregate operation retains its own transaction boundary;
- capacity, Payment, unresolved Deferred Payment, and Booking-confirmation failures stop the happy path;
- Credit ownership remains unresolved under H-17;
- Shipment creation occurs after Booking confirmation in a separate transaction;
- Shipment failure does not automatically revert Booking confirmation;
- concrete sync/async and reliability mechanisms remain deferred.

This review prevented the AI-generated sequence from turning process coordination into Domain ownership, from visually bypassing failure conditions, or from resolving unresolved business rules merely to complete the diagram.

## AI-Assisted Consistency and Failure Handling Review

AI was used to produce an initial consistency and failure-handling design for the required Booking fulfilment scenarios.

The generated design was reviewed against the approved Domain Design, Main Booking Sequence, business invariants, accepted assumptions, and unresolved hotspots.

The review focused on preventing architectural mechanisms from silently inventing missing business rules.

### 1. Compensation Was Separated from Transaction Rollback

**AI-assisted design reviewed**

Several failure scenarios involved actions that had already committed in another Aggregate.

This created a risk of describing recovery as if an earlier database transaction could simply be rolled back.

**Candidate correction**

I explicitly distinguished:

- local transaction rollback before commit;
- compensating business action after another Aggregate has already committed.

For example:

`ReserveCapacity`
→ transaction commits

later:

`BookingCancelled`
→ `ReleaseCapacity`

`ReleaseCapacity` is not a rollback of the previous capacity transaction.

It is a new business operation owned by Voyage & Capacity.

The Process Manager may coordinate that action, but it must not directly modify capacity.

---

### 2. Payment Failure Did Not Automatically Release Capacity

**Initial architectural temptation**

Because capacity is reserved before Payment, a natural recovery suggestion after:

`PaymentFailed`

was:

`ReleaseCapacity`

**Problem identified**

The challenge does not define what happens to reserved capacity after Payment failure.

Hotspot H-08 explicitly leaves this unresolved.

Possible business behaviors could include:

- retaining the reservation;
- releasing it immediately;
- releasing it after timeout;
- releasing it only after explicit cancellation.

Selecting one would invent a business rule.

**Candidate correction**

The reviewed architecture therefore states only:

`PaymentFailed`
→ Booking cannot confirm.

The consequence for an existing capacity reservation remains unresolved under H-08.

No automatic `ReleaseCapacity` compensation is selected for Payment failure.

This was an intentional rejection of an apparently reasonable but unsupported architecture decision.

---

### 3. Technical Retry and Business Payment Retry Were Kept Separate

**AI-assisted failure analysis**

Retry naturally appeared as a possible Payment recovery mechanism.

**Problem identified**

"Retry" can mean two materially different things:

- retrying the same technical operation after infrastructure failure;
- starting another business Payment attempt after a Payment has genuinely failed.

The second behavior is not defined by the challenge.

**Candidate correction**

The architecture distinguishes:

**Technical Payment Retry**

Re-execution of the same settlement obligation because of a technical failure.

**Business Payment Retry**

A new business attempt following an authoritative `PaymentFailed` outcome.

Whether Business Payment Retry is allowed remains hotspot H-10.

The architecture therefore does not turn a technical retry policy into an unsupported business rule.

---

### 4. Capacity Concurrency Remained Inside Voyage & Capacity

**AI-assisted analysis**

The scenario where two Bookings compete for the last available capacity required an explicit concurrency strategy.

**Candidate decision**

The no-overbooking guarantee must be protected inside exactly one capacity-owning consistency boundary.

The Process Manager does not solve this race.

The required logical behavior is:

two concurrent reservation attempts
→ one capacity-owning Aggregate consistency decision
→ at most one reservation commits
→ the losing request is rejected

Possible implementation mechanisms include:

- optimistic concurrency;
- pessimistic locking;
- atomic conditional update.

No concrete EF Core mechanism was selected during architecture design.

**Candidate rationale**

Concurrency protection is part of the Voyage & Capacity invariant, not workflow coordination.

Moving it into the Process Manager would incorrectly separate the invariant from the state it protects.

---

### 5. Duplicate Payment Callback Was Treated as Idempotency, Not Compensation

**AI-assisted failure analysis**

Duplicate Payment callback delivery was one of the required challenge scenarios.

**Candidate review**

A duplicate callback does not represent a previous business action that needs to be compensated.

Instead, repeated delivery must have no additional effective business consequence.

The logical responsibilities were separated:

- Payment & Settlement must not successfully settle the same obligation more than once;
- Booking must not effectively confirm multiple times because the same Payment outcome is delivered again;
- the Process Manager must not advance the same workflow step multiple times.

**Candidate decision**

This is an idempotency requirement across logical boundaries, not a compensation scenario.

Concrete mechanisms such as:

- Inbox;
- callback-deduplication storage;
- message identifiers;
- broker delivery semantics;

were intentionally deferred to the Reliability Strategy.

---

### 6. Shipment Failure Was Modelled as Forward Recovery

**AI-assisted failure analysis**

Shipment creation happens after Booking confirmation.

A possible recovery model could have attempted to reverse Booking confirmation when Shipment creation failed.

**Problem identified**

Booking confirmation has already committed in a different Aggregate and Bounded Context.

Under accepted assumption A-10:

`ShipmentCreationFailed`

does not automatically undo:

`BookingConfirmed`

**Candidate correction**

The final design keeps Booking in the `Confirmed` state.

The following automatic actions were rejected:

- unconfirm Booking;
- cancel Booking;
- roll back the Booking transaction.

Potential recovery categories may include:

- retrying Shipment creation;
- operational intervention;
- another explicit recovery action.

The exact recovery behavior remains hotspot H-11.

This is therefore treated as **forward recovery**, not rollback.

---

### 7. Booking Cancellation Has a Justified Compensation

**AI-assisted failure analysis**

The challenge explicitly requires handling cancellation after capacity reservation.

**Reviewed evidence**

Accepted assumption A-08 states that unused reserved capacity is released when Booking is cancelled.

**Candidate decision**

This is one scenario where an explicit compensation is justified:

`BookingCancelled`
→ Process Manager requests `ReleaseCapacity`
→ Voyage & Capacity performs the release

The responsibilities remain separated:

- Booking owns cancellation;
- Process Manager coordinates the consequence;
- Voyage & Capacity owns capacity release.

No refund, Payment cancellation, cancellation fee, or credit restoration behavior was added because H-12 and H-13 remain unresolved.

---

### 8. Failure Scenarios Without Committed State Were Not Given Artificial Compensation

**AI-assisted review**

There was a risk of assigning compensation to every failure scenario merely to make the architecture appear complete.

**Candidate correction**

I explicitly rejected that approach.

Examples:

Expired Quotation before acceptance:

`AcceptQuotation`
→ rejected

No downstream state was committed.

Therefore:

no compensation.

Capacity unavailable:

`ReserveCapacity`
→ rejected

No reservation was committed.

Therefore:

no compensation.

A compensation exists only where an already committed business action genuinely requires another business action to offset its effect.

---

### 9. Guarantee Classification Was Corrected

**Initial AI-generated classification**

Some architectural guarantees were initially grouped together as if they had the same source strength.

**Problem identified**

The reviewed requirements distinguish between:

- explicit requirements;
- derived behavior;
- candidate-approved assumptions.

Treating them as equivalent would overstate certainty.

**Candidate correction**

The final architecture separates the guarantees.

**Explicit / Required**

Examples include:

- two concurrent Bookings must not both reserve the last available capacity;
- duplicate Payment callbacks must not produce duplicate effective Booking confirmation;
- Shipment may only be created for a confirmed Booking.

**Derived**

`INV-05`

Acceptance of an already expired Quotation is rejected.

`INV-12`

Available capacity must not become negative as a derived implication of the explicit no-overbooking requirement.

**Assumption-dependent**

`A-08`

Booking cancellation releases unused reserved capacity.

`A-10`

Shipment creation failure does not automatically undo Booking confirmation.

This classification prevents candidate assumptions or derived implications from being presented as explicit source requirements.

---

### 10. Agreement Revalidation Was Kept Conservative

**AI-assisted wording reviewed**

One version of the failure design could be interpreted as requiring Agreement validation before every Booking progression step.

**Problem identified**

Hotspot H-03 still leaves validation timing unresolved.

**Candidate correction**

The architecture now states conservatively:

- Booking creation fails when creation-required Agreement eligibility fails;
- a later step fails only when that step actually requires Agreement revalidation and that revalidation fails.

The architecture does not claim that Agreement must be revalidated on every Booking transition.

---

### Consistency and Failure Handling Review Outcome

AI was useful for systematically enumerating the required failure scenarios and possible recovery mechanisms.

Candidate review changed several important conclusions:

- compensation is a new business action, not rollback of another Aggregate transaction;
- `PaymentFailed` does not automatically release capacity because H-08 remains unresolved;
- Technical Payment Retry and Business Payment Retry remain different concepts;
- capacity concurrency remains inside Voyage & Capacity;
- duplicate Payment delivery is handled as idempotency rather than compensation;
- Shipment creation failure uses forward recovery and does not automatically revert Booking confirmation;
- Booking cancellation justifies `ReleaseCapacity` under A-08;
- failures with no committed downstream state do not require artificial compensation;
- guarantees are explicitly classified as required, derived, or assumption-dependent;
- Agreement revalidation timing remains unresolved rather than being generalized.

The final consistency model therefore preserves both Aggregate boundaries and business uncertainty instead of using technical recovery mechanisms to invent missing domain rules.