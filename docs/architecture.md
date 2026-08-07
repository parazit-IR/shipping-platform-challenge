# Architecture Document

> Canonical architecture document for the Backend Architecture Challenge.
>
> **Source basis for Section 1:**
> 1. Original Backend Architecture Challenge
> 2. Candidate-approved `docs/requirements-analysis.md`
> 3. Candidate-reviewed `docs/diagrams/event-storming.md`
> 4. Candidate-reviewed Domain Design decisions produced during the AI-assisted design review
>
> Section 1 is Domain Design only. Architecture, implementation, persistence, integration, and deployment choices are intentionally deferred to later sections.

## 1. Domain Design

The Event Storming boundaries and decision owners are treated as discovery inputs rather than automatic Bounded Context or Aggregate decisions. The reviewed design below is based on business language, lifecycle, invariant ownership, and consistency boundaries.

### 1.1 Core Domain and Subdomains

| Subdomain | Classification | Business responsibility | Significance |
| --- | --- | --- | --- |
| **Booking Commitment** | **Candidate Core Domain** | Represents the Customer transportation request and determines when it may become a confirmed commercial commitment | Central to the challenge, but competitive differentiation is not proven |
| **Commercial Relationship & Agreement** | Supporting | Customer existence for commercial purposes, Agreement terms, eligibility, route/container restrictions, payment terms, and credit terms | Enables Booking commitment |
| **Pricing & Quotation** | Supporting | Calculates and manages time-limited priced commercial offers | Important domain capability; no evidence of proprietary pricing differentiation |
| **Voyage & Capacity** | Supporting | Scheduled journeys and reservation of scarce capacity | Domain-specific with strong consistency requirements |
| **Shipment / Operational Execution** | Supporting | Operational execution after Booking confirmation | Necessary downstream capability; lifecycle is only minimally specified |
| **Payment & Settlement** | Generic | Settlement lifecycle and protection against repeated successful settlement | Common capability with an external payment provider outside the domain |
| **Customer identity / registry concerns** | Generic for current scope | Establishes that a business Customer exists | No substantial Customer-specific lifecycle is supplied |
| **Equipment / Physical Container** | Deferred | Physical equipment allocation after confirmation | Insufficient behavior is supplied to classify confidently |

**Booking Commitment remains a Candidate Core Domain.** Booking is the central commercial commitment and lifecycle model, but it does not own Agreement eligibility, Quotation validity, capacity availability, Payment settlement, or Shipment execution. Whether Booking Commitment is strategically differentiating remains a business question.

**Traceability:** BR-05, INV-02, INV-04, INV-06, INV-08; challenge §§3–5; reviewed Domain Design decision.

---

### 1.2 Bounded Contexts

| Event Storming candidate | Reviewed decision | Proposed Bounded Context | Boundary reason |
| --- | --- | --- | --- |
| Customer | Treat as concept inside another Bounded Context | **Commercial Relationship** | Current Customer behavior is too thin for a separate language/model boundary |
| Commercial Agreement | Keep as the primary model of Commercial Relationship | **Commercial Relationship** | Owns Agreement terms and eligibility decisions |
| Booking | Keep | **Booking** | Owns transportation-request lifecycle, commercial commitment, confirmation, and cancellation |
| Pricing & Quotation | Keep | **Pricing & Quotation** | Owns price calculation, offer validity, expiration, and acceptance |
| Voyage & Capacity | Keep | **Voyage & Capacity** | Owns Voyage/capacity language and the no-overbooking invariant |
| Payment & Settlement | Keep | **Payment & Settlement** | Owns settlement lifecycle and settlement-level business safety |
| Shipment / Operational Execution | Keep | **Shipment Execution** | Owns operational execution after commercial confirmation |
| Equipment / Physical Container | Defer | None yet | Insufficient lifecycle and allocation rules are supplied |

**Commercial Relationship** is authoritative for Customer existence in this scope, Agreement terms, and Agreement eligibility.

**Booking** is the central commercial commitment and lifecycle model. It references decisions made in other contexts but does not imply responsibility for coordinating the end-to-end process; coordination is deferred to the Architecture phase.

**Pricing & Quotation** owns the priced offer and its validity/acceptance rules.

**Voyage & Capacity** owns scheduled-journey capacity and the reservation/release rules that protect no-overbooking.

**Payment & Settlement** owns the settlement obligation and Payment lifecycle. Duplicate-delivery detection mechanisms are not part of this Domain Design.

**Shipment Execution** owns the Shipment operational lifecycle.

**PhysicalContainer** remains outside Booking. `ContainerRequest` represents Customer demand; PhysicalContainer represents an operational asset. A separate Physical Container Bounded Context remains deferred. **Traceability:** BR-11, A-11, H-15.

---

### 1.3 Aggregate Catalogue

| Domain concept | Reviewed decision | Reason |
| --- | --- | --- |
| **Booking** | **Aggregate Root** | Protects Booking lifecycle and local confirmation/cancellation consistency |
| **Agreement** | **Candidate Aggregate Root / domain decision model** | Clearly owns eligibility and terms, but the supplied behavior does not prove a state-changing Aggregate consistency boundary |
| **Quotation** | **Recommended Aggregate Root** | Has identity, time-limited validity, acceptance behavior, and commercial-offer lifecycle |
| **Voyage / VoyageCapacity** | **Provisional: prefer Voyage as Aggregate Root** | The challenge places total and available capacity directly on Voyage; `VoyageCapacity` remains an alternative/domain responsibility |
| **Payment** | **Candidate Aggregate Root** | One settlement obligation and its lifecycle form a likely consistency boundary |
| **Shipment** | **Candidate Aggregate Root** | Has independent operational identity/lifecycle and creation validity |
| Customer | No independent Aggregate justified yet | Only existence behavior is supplied in current scope |
| **ContainerRequest** | **PROVISIONAL Value Object inside Booking** | No stable independent identity or lifecycle is supplied |
| **CapacityReservation** | Candidate child Entity of the capacity-owning Aggregate | Has Booking association and release semantics; expiration remains unresolved |
| PhysicalContainer | Deferred | Insufficient behavior to define an Aggregate boundary |

A domain decision owner is not automatically an Aggregate Root. Aggregate Root status requires evidence of a state-changing consistency boundary.

---

### 1.4 Booking Aggregate

**Booking is an Aggregate Root.** It represents the Customer transportation request and its commercial commitment lifecycle.

| Booking concept | Modelling decision |
| --- | --- |
| `BookingId` | Value Object representing Aggregate identity |
| `CustomerId` | External reference to Commercial Relationship |
| `AgreementId` | External reference to the Agreement decision model |
| `Origin`, `Destination` | Value Objects inside Booking |
| `RequestedVoyageId` | External reference to Voyage & Capacity |
| `ContainerRequests` | Collection of **PROVISIONAL Value Objects** |
| `QuotationId` | External reference to Pricing & Quotation |
| `BookingStatus` | Booking lifecycle value |

Booking does not contain Customer, Agreement, Voyage, Quotation, Payment, Shipment, or PhysicalContainer entities merely because it references them.

Minimum supplied states are `Draft`, `QuotationRequested`, `Quoted`, `PendingCapacity`, `PendingPayment`, `Confirmed`, `Cancelled`, and `Completed`; the complete legal transition graph is not defined.

Key Booking rules are:

- Customer must exist before Booking creation (`INV-01`).
- Booking must reference an eligible Agreement (`INV-02`; H-01 remains open).
- At least one Container Request is required before quotation (`INV-03`).
- A valid Quotation is required before confirmation (`INV-04`).
- Voyage capacity must be reserved before confirmation (`INV-06`).
- Applicable immediate-payment, deferred-payment, or credit conditions must be satisfied before confirmation (`INV-08`).
- Duplicate payment callback delivery must not cause multiple Booking confirmations (`INV-10`); duplicate-delivery detection itself is architectural.
- `Cancelled` immutability remains provisional (`INV-13`, H-19).

Under A-01/A-02, Draft may temporarily have no Container Requests or Quotation reference. Under A-06, material pricing-input changes invalidate the current Quotation association and require repricing; the exact full set remains H-04.

Booking confirmation uses authoritative evidence that Agreement, Quotation, capacity, and applicable payment/credit conditions have been satisfied. Those models remain outside the Booking Aggregate.

Cancellation is supported, including after capacity reservation, but permitted states and financial consequences remain H-12/H-13. `Completed` is a supplied state, but its trigger remains H-14.

---

### 1.5 Commercial Relationship / Agreement

**Commercial Relationship remains a separate Bounded Context** and is authoritative for Agreement terms and eligibility.

**Agreement = Candidate Aggregate Root / domain decision model.** The supplied challenge clearly requires an eligibility decision, but supplies no complete Agreement lifecycle or state-changing behavior sufficient to prove that Agreement needs its own Aggregate consistency boundary.

Agreement may evaluate validity period, payment terms, credit limit, discount rules, allowed routes, allowed Container types, and Customer association under A-03. Its central decision is conceptually: **Is this Agreement eligible for this Booking?** `ValidateAgreement` may be a read-only domain decision; no modifying transaction is implied unless Agreement state actually changes.

Final Aggregate Root status therefore remains provisional pending further consistency-boundary evidence. H-01, H-02, and H-17 remain unresolved.

---

### 1.6 Pricing & Quotation

**Pricing & Quotation remains a separate Bounded Context. Quotation remains the recommended Aggregate Root.**

Quotation has identity, price, currency, price breakdown, expiration, validity, and acceptance behavior. Its priced commercial contents represent an offered snapshot; under A-06, material pricing-input changes require repricing rather than silently mutating the existing offer.

Key rules:

- Quotation contains price, currency, price breakdown, and expiration (`BR-04`).
- An expired Quotation cannot be used to confirm Booking (`INV-04`).
- Acceptance of an already expired Quotation is rejected under the approved derived behavior (`INV-05`).

H-05 remains open regarding accepted-Quotation validity after expiration, and H-18 remains open regarding validity criteria beyond expiration. No automatic re-quotation behavior is introduced.

---

### 1.7 Voyage & Capacity

**Voyage & Capacity remains a separate Bounded Context.** The challenge defines Voyage with origin, destination, departure/arrival dates, status, total capacity, and available capacity.

Two Aggregate shapes remain valid candidates:

| Criterion | **Voyage as Aggregate Root** | **VoyageCapacity as Aggregate Root** |
| --- | --- | --- |
| Model shape | Voyage owns schedule/status, total/available capacity, and CapacityReservations | VoyageCapacity references `VoyageId` and owns capacity/reservations separately |
| Direct support from challenge | **Strong** — capacity is defined on Voyage | Partial — requires extracting capacity from Voyage |
| Separate capacity lifecycle supplied | Not needed | Not supplied |
| Protects no-overbooking | Yes | Yes |
| Current decision | **Provisionally preferred** | Retained as alternative/domain responsibility |

**Provisional decision: prefer `Voyage` as Aggregate Root** because it is the smallest model directly supported by the challenge. `VoyageCapacity` remains a meaningful domain responsibility and may become a separate Aggregate if later requirements establish an independent capacity lifecycle.

Regardless of naming, **exactly one logical consistency boundary** must protect `AvailableCapacity >= 0`. If two Bookings compete for the last unit, one may succeed and the other must be rejected; both must never succeed.

`CapacityReservation` remains a candidate child Entity. A-07 keeps reservation all-or-nothing for the simplified scope; A-08 releases unused reserved capacity on cancellation. H-06, H-07, and H-08 remain unresolved.

---

### 1.8 Payment & Settlement

**Payment & Settlement remains a separate Bounded Context. Payment remains a Candidate Aggregate Root.** The likely consistency boundary is one settlement obligation and its lifecycle (`Pending`, `Processing`, `Succeeded`, `Failed`, `Cancelled`).

Domain responsibilities:

- the same settlement obligation must not achieve successful processing more than once;
- repeated technical processing of the same obligation must not charge the Customer twice (`INV-09`);
- duplicate callback delivery must not lead to duplicate Booking confirmation (`INV-10`).

**Technical Payment Retry** is re-execution of the same settlement operation after a technical failure. **Business Payment Retry** is a new business attempt after a failed outcome; whether it is allowed remains H-10. No business retry behavior is invented.

The **Domain Model does not require storage of external callback identity**. How duplicate external delivery is detected belongs to the Architecture phase. The domain requirement is only the business outcome: one settlement obligation must not be successfully processed more than once.

`PaymentFailed` does not satisfy Booking confirmation requirements (A-09). H-08 remains open for reserved capacity, H-09a/H-09b remain open for payment-arrangement selection and deferred-payment satisfaction, and H-17 remains open for credit rules.

---

### 1.9 Shipment Execution

**Shipment Execution remains a separate Bounded Context. Shipment remains a Candidate Aggregate Root.**

Shipment owns the operational lifecycle `Planned`, `Loaded`, `InTransit`, `Delivered`, `Completed`, with candidate identity `ShipmentId` and an external `BookingId` reference.

A Shipment may only be created when authoritative evidence shows the Booking is Confirmed (`INV-11`). This is a cross-Aggregate precondition, not a reason to place Booking inside Shipment or to combine their consistency boundaries.

Under A-10, Shipment creation failure does not automatically undo `BookingConfirmed`. Recovery remains H-11 and Shipment cardinality remains H-16. PhysicalContainer allocation remains outside the current Shipment model because the equipment lifecycle is deferred.

---

### 1.10 Value Objects

| Value Object / value concept | Context / owner | Notes |
| --- | --- | --- |
| `BookingId` | Booking | Aggregate identity value |
| `Origin`, `Destination` | Booking and other contexts in their own local models | Shared terminology does not imply one shared model |
| `BookingStatus` | Booking | Booking lifecycle state |
| `ContainerRequest` | Booking | **PROVISIONAL Value Object** containing Type, Size, Quantity, Weight |
| `CustomerId`, `AgreementId` | Commercial Relationship identities referenced by Booking | External references |
| `QuotationId` | Pricing & Quotation | External reference from Booking |
| `VoyageId` | Voyage & Capacity | External reference from Booking |
| `PaymentId` | Payment & Settlement | Candidate Payment identity |
| `ShipmentId` | Shipment Execution | Candidate Shipment identity |
| `Money` / amount, `Currency` | Context-local value concepts | Same terminology does not imply one shared model |
| `PriceBreakdown`, `Expiration` | Pricing & Quotation | Quotation offer values |
| `ValidityPeriod`, `PaymentTerms` | Commercial Relationship | Agreement terms |
| `CapacityAmount` | Voyage & Capacity | Exact capacity unit remains H-06 |

`ContainerRequest = PROVISIONAL Value Object inside Booking` because no stable independent identity or lifecycle is supplied. Entity status must be reconsidered if later requirements make Container Requests independently addressable, give them request-specific status, or allow individual modification. It is **not** an independent Aggregate under current evidence.

---

### 1.11 Business Invariants

| ID | Invariant / rule | Classification | Primary authority |
| --- | --- | --- | --- |
| `INV-01` | Booking cannot be created unless the referenced Customer exists | Explicit | Commercial Relationship evidence used by Booking creation |
| `INV-02` | Booking must reference an eligible active/valid Agreement | Explicit; terminology ambiguous | Commercial Relationship eligibility; Booking progression |
| `INV-03` | At least one Container Request is required before quotation | Explicit | Booking |
| `INV-04` | Booking requires a valid Quotation before confirmation; expired Quotation cannot confirm Booking | Explicit | Pricing & Quotation validity; Booking confirmation |
| `INV-05` | Acceptance of an already expired Quotation is rejected | Derived expected behavior | Pricing & Quotation |
| `INV-06` | Voyage capacity must be reserved before Booking confirmation | Explicit | Capacity-owning Aggregate; Booking requires evidence |
| `INV-07` | Successful reservations must not exceed available Voyage capacity, including under concurrency | Explicit | Exactly one capacity-owning consistency boundary |
| `INV-08` | Booking cannot be confirmed until applicable payment/deferred-payment/credit conditions are satisfied | Explicit | Booking confirmation using authoritative evidence |
| `INV-09` | Technical retry of the same payment obligation must not charge twice | Explicit | Payment & Settlement business meaning |
| `INV-10` | Duplicate payment callback delivery must not cause multiple Booking confirmations | Explicit | Payment/Booking business semantics; duplicate-delivery mechanism is architectural |
| `INV-11` | Shipment can only be created for a confirmed Booking | Explicit | Shipment creation with confirmed-Booking evidence |
| `INV-12` | Available capacity must not become negative | Derived implication | Capacity-owning Aggregate |
| `INV-13` | Cancelled Booking cannot be modified or confirmed | **Provisional / suggested** | Booking if confirmed by business |

Accepted assumptions remain assumptions: A-01 incomplete Draft; A-02 lifecycle-dependent Quotation reference; A-03 Agreement belongs to Booking Customer; A-04 Agreement restrictions apply; A-05 Agreement revalidation; A-06 material changes invalidate Quotation; A-07 all-or-nothing capacity; A-08 cancellation releases unused capacity; A-09 failed settlement prevents confirmation; A-10 Shipment failure does not undo confirmation; A-11 ContainerRequest differs from PhysicalContainer.

---

### 1.12 Data Ownership

Data ownership here means **business-information authority**, not a persistence boundary.

| Bounded Context | Authoritative for | References / consumes |
| --- | --- | --- |
| **Commercial Relationship** | Customer existence; Agreement terms and eligibility; validity; payment/credit terms; discounts; allowed routes/types | Booking/request facts needed for eligibility |
| **Booking** | Booking identity and lifecycle; Origin/Destination as Booking understands them; requested Voyage reference; ContainerRequests; Quotation association; confirmation/cancellation | CustomerId, AgreementId, VoyageId, QuotationId; authoritative capacity/payment/credit outcomes |
| **Pricing & Quotation** | Quotation identity; price; currency; breakdown; expiration; validity; acceptance | Customer, Agreement, route, Voyage, and Container demand as pricing inputs |
| **Voyage & Capacity** | Voyage schedule/status within scope; total/available capacity; reservations; releases | BookingId and capacity demand |
| **Payment & Settlement** | Payment obligation; lifecycle; settlement outcome; prevention of repeated successful settlement | BookingId and settlement inputs |
| **Shipment Execution** | Shipment identity and operational lifecycle | BookingId and confirmed-Booking evidence |
| **Equipment / Physical Container** | Deferred | No authority assigned yet |

Booking therefore does not own Agreement terms, Quotation price/validity, available capacity, Payment lifecycle, Shipment lifecycle, or PhysicalContainer assets.

---

### 1.13 Transaction Boundaries

A transaction boundary here means the **logical strong-consistency boundary for a state-changing Aggregate decision**. A domain decision may be read-only, and outcomes from other models may be supplied as preconditions without joining their Aggregate transactions.

| Business action | External / cross-model precondition | Local consistency boundary |
| --- | --- | --- |
| **Create Booking** | Customer exists; required Agreement eligibility succeeded | Create one valid initial Booking state |
| **Validate Agreement** | Customer/Booking/request facts supplied as decision inputs | Coherent eligibility decision against Agreement terms; no write implied unless Agreement state changes |
| **Add Container Request** | Relevant validated commercial constraints if applicable | Booking contents and Quotation invalidation under A-06 |
| **Request Quotation** | Booking-local state | Booking enforces at least one ContainerRequest and its own transition |
| **Calculate Quotation** | Pricing inputs supplied from authoritative models | Create one coherent Quotation offer |
| **Accept Quotation** | Customer acceptance intent | Quotation validates and records acceptance |
| **Reserve / Release Capacity** | Voyage identity, demand, or valid release reason | Capacity-owning Aggregate changes reservation and available capacity atomically as one logical decision |
| **Process Payment** | Settlement obligation and inputs established | Payment protects its own lifecycle and prevents repeated successful settlement |
| **Confirm Booking** | Evidence of Agreement, Quotation, capacity, and applicable payment/deferred/credit satisfaction | Booking alone performs its transition to `Confirmed` |
| **Cancel Booking** | Cancellation intent and relevant external facts | Booking decides its own cancellation transition; downstream consequences remain separate decisions |
| **Create Shipment** | External/application evidence that Booking is `Confirmed` | Shipment creates a valid initial Shipment state |
| **Progress Shipment** | Required operational facts | Shipment protects its own operational transition |

The required flow `AcceptQuotation -> ReserveCapacity -> ProcessPayment / ValidateCredit -> ConfirmBooking -> CreateShipment` crosses distinct domain authorities. It is therefore **not one Aggregate and not one transaction**. Coordination is intentionally deferred to the Architecture phase.

---

### 1.14 Remaining Domain Hotspots

All reviewed hotspots remain unresolved. Detailed discussion remains in `docs/diagrams/event-storming.md`; this table preserves their status for Domain Design traceability.

| ID | Remaining hotspot |
| --- | --- |
| **H-01** | What exact conditions make an Agreement active and valid for a Booking? |
| **H-02** | Must the Agreement belong to the same Customer as the Booking? |
| **H-03** | Which validations are creation-blocking versus enforced later? |
| **H-04** | Which Booking changes invalidate an existing Quotation? |
| **H-05** | Does an accepted Quotation remain commercially binding past original expiration? |
| **H-06** | How do Container type, size, quantity, and weight consume Voyage capacity? |
| **H-07** | Does a capacity reservation expire automatically, and after how long? |
| **H-08** | What happens to reserved capacity when Payment fails? |
| **H-09a** | What selects immediate payment, deferred payment, or credit-based confirmation, and where does that decision live? |
| **H-09b** | What exact condition satisfies deferred-payment requirements? |
| **H-10** | Is Business Payment Retry permitted after `PaymentFailed`? |
| **H-11** | What happens after Shipment creation fails for a confirmed Booking? |
| **H-12** | Which Booking states permit cancellation, and what happens to capacity, payment, and credit? |
| **H-13** | What are the refund and cancellation-fee rules? |
| **H-14** | What event moves Booking to `Completed`? |
| **H-15** | Are Container Requests and allocated Physical Containers distinct concepts with separate lifecycles? |
| **H-16** | How many Shipments may one confirmed Booking have? |
| **H-17** | Are credit reservation, consumption, restoration, and concurrency rules needed, and where do they live? |
| **H-18** | What makes a Quotation valid beyond not being expired? |
| **H-19** | Is a Cancelled Booking genuinely immutable? |

No behavior is added to resolve these hotspots. In particular, capacity-reservation expiration, `PaymentFailed` capacity behavior, Business Payment Retry, cancellation financial consequences, Shipment recovery, Shipment cardinality, and Booking completion remain open.

---

### 1.15 Boundary Terminology

These concepts are distinct and must not be treated as interchangeable.

| Term | Meaning in this document | Not interchangeable with |
| --- | --- | --- |
| **Subdomain** | A portion of the business problem space classified by responsibility and strategic significance | Bounded Context, Module, Aggregate, Microservice, Database Boundary |
| **Bounded Context** | A boundary within which a particular domain model and Ubiquitous Language are consistent | Module, Aggregate, Microservice, Database Boundary |
| **Module** | A software-organization boundary chosen later to enforce implementation dependencies | Bounded Context, Aggregate, Microservice |
| **Aggregate** | A cluster of domain state treated as one logical consistency boundary for state-changing decisions | Business noun, Bounded Context, Module, Microservice |
| **Aggregate Root** | The domain object/concept through which changes to an Aggregate consistency boundary are controlled | Any generic decision owner; Agreement is still only a candidate root |
| **Microservice** | A runtime/deployment architecture boundary selected later for architectural reasons | Bounded Context, Module, Aggregate |
| **Database Boundary** | A persistence boundary selected later during architecture/implementation design | Bounded Context, Aggregate, Microservice |

A **Subdomain** describes the business problem space. A **Bounded Context** defines a model/language boundary. An **Aggregate** defines a strong consistency boundary inside a domain model, controlled through its **Aggregate Root**. **Module**, **Microservice**, and **Database Boundary** are later software/operational/persistence choices and must not be used as synonyms for the domain concepts.

---

## 2. Architecture Decision

This section documents the selected architecture decisions for the Backend Architecture Challenge. It justifies the architectural style and boundary strategy without yet designing concrete modules, integration flows, persistence structures, or deployment topology.

### 2.1 Architectural Problem

The reviewed domain is not a single uniform model. It contains several meaningful Bounded Contexts, including Booking, Commercial Relationship, Pricing & Quotation, Voyage & Capacity, Payment & Settlement, and Shipment Execution. Each context owns different language, rules, and invariants, so architecture is needed to preserve those boundaries in implementation rather than collapsing everything into one shared model.

The Booking lifecycle also crosses multiple domain authorities. Booking confirmation depends on Agreement eligibility, Quotation validity, capacity reservation, and payment or deferred-payment conditions that are not all owned by Booking itself. The architecture therefore must support cross-domain collaboration while keeping responsibility for each business decision inside the correct domain authority.

At the same time, several Aggregates require local strong consistency. Booking lifecycle transitions, Quotation validity decisions, capacity reservation rules, and payment-settlement safety are all examples of decisions that must remain internally consistent within their own Aggregate boundaries. That favors an architecture where Aggregate transactions are local and strongly consistent.

The full Booking workflow must not become one large transaction. The end-to-end process spans multiple domains with different authorities and different failure cases. Treating the entire workflow as a single transaction would blur ownership, increase coupling, and create an unrealistic consistency model across distinct business decisions. Cross-domain failure handling is therefore required, but it should be handled explicitly rather than by pretending the whole workflow is one atomic unit.

The challenge scope also matters. Only one vertical slice must be implemented, so the architecture should create strong boundaries without paying the full cost of distributed infrastructure up front. The domain is meaningful enough to require explicit modularity, but the current scope does not justify unnecessary distributed-system complexity.

### 2.2 Selected Architecture — Modular Monolith

The selected system architecture is a Modular Monolith. This provides explicit module boundaries inside one deployable application, allowing the solution to reflect the domain structure without introducing premature runtime distribution.

A Modular Monolith fits this challenge because it supports:

- explicit module boundaries aligned to domain responsibilities;
- controlled dependencies between modules rather than unrestricted coupling;
- independent domain models inside each module;
- local transactions inside module-owned consistency boundaries;
- simpler development and deployment for a single-team challenge scope;
- easier testing, including fast local and integration testing;
- lower operational complexity than a distributed system;
- preservation of DDD boundaries in code;
- future extraction capability if some modules later justify becoming separate services.

This choice is important because Modular Monolith does not mean one shared Domain Model. It does not permit unrestricted access between modules, shared ORM entities, or arbitrary cross-module database access. Each module must keep its own model private, expose only explicit contracts, and prevent other modules from directly manipulating its persistence model.

In other words, the value of the Modular Monolith is boundary discipline with simpler operations. The application is deployed as one unit, but the codebase is not treated as one undifferentiated model.

### 2.3 Lightweight Hexagonal Architecture

Inside each business module, the selected internal architecture is Lightweight Hexagonal Architecture applied pragmatically rather than ceremonially.

The intended shape is:

```text
Driving adapters
    ↓
Application
    ↓
Domain
    ↑
Ports
    ↑
Driven adapters / Infrastructure
```

The purpose is to keep the Domain independent of delivery and infrastructure concerns. Domain logic must not depend on ASP.NET Core, EF Core, PostgreSQL, messaging technology, payment SDKs, or external APIs. Those technologies belong in adapters and infrastructure around the Domain, not inside it.

This is intentionally lightweight. The goal is not to create interfaces for every class or to introduce abstraction layers by default. Abstractions should exist only when they are justified. In this design, every abstraction must satisfy at least one of the following:

1. Protect the Domain from technology.
2. Express a meaningful module or Bounded Context boundary.
3. Provide meaningful testability.

If an abstraction satisfies none of those conditions, it should not exist. This keeps the architecture disciplined without becoming ceremonial. The result is a module structure where the Domain remains clean and technology-independent, while the application layer coordinates use cases and adapters handle transport, persistence, and external integration details.

### 2.4 Microservice-Ready Boundary Strategy

The evolution principle is "Microservice-ready, not Microservice-first."

That means future extraction capability should come from disciplined boundaries now, not from introducing distributed infrastructure before there is operational evidence that it is needed. The current architecture should preserve the option to extract, but it should not assume that every module will eventually become a Microservice.

This boundary strategy establishes the following rules:

- each module owns its Domain Model;
- internal Domain types are private to the owning module;
- modules communicate through explicit contracts;
- no shared ORM entities between modules;
- no direct manipulation of another module's persistence model;
- cross-module references use IDs or contract data;
- no cross-module object graph navigation;
- Aggregate transactions remain local;
- module dependencies must be controlled.

These rules matter more than whether the system currently runs in one process or many. If boundaries stay explicit, the system can evolve later with less rework. If boundaries erode, later extraction becomes difficult regardless of the initial architectural label.

### 2.5 Rejected Alternative — Microservices

Microservices are rejected for the current stage, not because they are inherently bad, but because their additional cost is currently unjustified.

The domain does have meaningful boundaries, but there is currently insufficient evidence requiring independent deployment, independent scaling, independent team ownership, process-level fault isolation, different technology stacks, or independent operational lifecycle management. The challenge does not establish those needs strongly enough to justify a distributed architecture now.

Choosing Microservices at this stage would introduce costs that are disproportionate to the current scope:

- network failure modes between domains that currently can collaborate in-process;
- distributed consistency concerns across business operations;
- broader use of eventual consistency as an architectural default;
- messaging complexity for cross-service communication;
- observability complexity across process boundaries;
- deployment complexity for multiple independently running services;
- harder local development and testing.

Those costs can be justified when operational or organizational requirements demand them. For this challenge, they would be premature. The architecture needs strong boundaries, but it does not yet need the complexity of distributed deployment.

### 2.6 Trade-offs

The main benefits of the Modular Monolith are:

- simpler deployment;
- easier development;
- simpler testing;
- lower operational overhead;
- easier local transactions;
- domain boundaries can still be enforced;
- easier initial evolution while domain knowledge is incomplete.

The main risks are:

- accidental module coupling;
- developers bypassing contracts;
- shared-database temptation;
- whole-application deployment;
- future extraction becomes difficult if boundaries erode.

These risks are real, but they are mitigated by boundary enforcement. If modules keep their own Domain Models private, depend only on explicit contracts, avoid shared ORM entities, avoid direct cross-module persistence access, and keep Aggregate transactions local, then the Modular Monolith preserves most of the architectural benefits that matter at this stage. The primary failure mode is not "being a monolith"; it is allowing module boundaries to decay.

### 2.7 Future Revisit Conditions

The decision should be revisited if some module later shows clear need for extraction based on operational or organizational evidence such as:

- independent scaling needs;
- independent deployment cadence;
- separate team ownership;
- strong fault-isolation requirements;
- substantially different workload characteristics;
- independent operational or SLA requirements;
- domain boundaries becoming stable and well understood.

A Bounded Context alone is not sufficient justification for a Microservice. A Bounded Context defines a domain-model boundary. Microservice extraction is a runtime and operational decision that should be driven by real system pressures, not by terminology alone.

### 2.8 Decision Summary

Selected:
Modular Monolith

Internal module architecture:
Lightweight Hexagonal Architecture

Domain modelling:
DDD

Evolution:
Microservice-ready, not Microservice-first

Rejected for now:
Microservices

Main reason:
The system needs strong explicit domain boundaries, but does not yet need independent deployment or distributed-system complexity.

---

## 3. High-Level Architecture

This section defines the high-level logical architecture of the selected Modular Monolith. It translates the reviewed Bounded Contexts into internal module boundaries without yet deciding interaction style, persistence design, project structure, or deployment topology.

### 3.1 Host

The system is hosted as one application Host inside one deployable Modular Monolith.

The Host is conceptually responsible for:

- application startup;
- composition root wiring;
- HTTP hosting;
- cross-cutting runtime configuration.

The Host is not a business module and must not contain domain logic, application use-case logic, or cross-module business coordination rules. Its responsibility is technical composition and runtime bootstrapping only.

Controllers, endpoints, transport contracts, and API surface are intentionally not designed yet. At this stage, the Host is only the entry point and wiring boundary around the business modules.

### 3.2 Logical Architecture

The reviewed Bounded Contexts suggest a strong initial module mapping. That mapping should not be accepted mechanically, but in this case each candidate module is justified because it owns distinct responsibilities, distinct information, and distinct consistency boundaries.

The proposed logical structure is:

- Commercial Relationship -> Commercial Module
- Booking -> Booking Module
- Pricing & Quotation -> Pricing Module
- Voyage & Capacity -> Voyage Module
- Payment & Settlement -> Payment Module
- Shipment Execution -> Shipment Module

This mapping is justified as follows:

- Commercial is cohesive because Agreement eligibility, Customer commercial existence, and payment or credit commercial terms all belong to one commercial-authority boundary. Splitting Customer from Agreement would create weak modules with tight coupling and no clearer invariant ownership.
- Booking is cohesive because Booking lifecycle, transportation request state, confirmation, cancellation, and `ContainerRequest` modelling belong to one commitment-focused lifecycle boundary.
- Pricing is cohesive because quotation calculation, priced offer validity, expiration, and acceptance form one commercial-offer lifecycle with its own decision model.
- Voyage is cohesive because Voyage data, capacity reservation, release behavior, and the no-overbooking invariant require one tightly controlled consistency boundary.
- Payment is cohesive because settlement obligation, payment lifecycle, and payment business outcome form one safety-critical settlement boundary.
- Shipment is cohesive because Shipment creation and operational progression form a downstream execution lifecycle that should not be merged into Booking merely because it references `BookingId`.

This is not a "one noun equals one module" design. The proposed modules are justified because each one aligns domain ownership, lifecycle, and invariant ownership in a way that improves dependency control and preserves future extraction options. None of the candidate modules should be split further based only on terminology.

The high-level shape is therefore:

```text
Shipping Platform

Host

Business Modules:
- Commercial
- Booking
- Pricing
- Voyage
- Payment
- Shipment
```

Each business module conceptually contains:

- Domain
- Application
- Infrastructure

This is Lightweight Hexagonal Architecture applied inside each module. It is intentionally minimal: only the layers needed to protect domain logic, coordinate use cases, and isolate infrastructure concerns are introduced.

### 3.3 Dependency Direction

Inside each module, dependency direction follows this rule:

```text
Infrastructure
    -> Application
    -> Domain
```

Driving adapters invoke Application use cases. Application coordinates the use case, enforces application-level flow, and may define outbound Ports when it needs information or actions from infrastructure or another module contract. Infrastructure implements those Ports and contains technology-specific concerns.

Domain remains at the center of the module and must not depend on:

- ASP.NET Core;
- EF Core;
- PostgreSQL;
- messaging;
- external SDKs.

This is a dependency rule, not yet a .NET project-structure decision. It does not require one project per layer or one assembly per layer. The current decision is only about allowed dependency direction and domain protection, not about physical code packaging.

### 3.4 High-Level Logical Diagram

```mermaid
flowchart TB
    subgraph Monolith["Shipping Platform - One Deployable Modular Monolith"]
        Host["ASP.NET Core Host<br/>Startup / Composition Root / HTTP Hosting / Runtime Configuration"]

        EntryNote["Module entry boundaries<br/>Driving adapters / entry points"]

        subgraph Commercial["Commercial Module"]
            CommercialEntry["Module Entry Boundary"]
            CommercialDomain["Domain"]
            CommercialApplication["Application"]
            CommercialInfrastructure["Infrastructure"]
        end

        subgraph Booking["Booking Module"]
            BookingEntry["Module Entry Boundary"]
            BookingDomain["Domain"]
            BookingApplication["Application"]
            BookingInfrastructure["Infrastructure"]
        end

        subgraph Pricing["Pricing Module"]
            PricingEntry["Module Entry Boundary"]
            PricingDomain["Domain"]
            PricingApplication["Application"]
            PricingInfrastructure["Infrastructure"]
        end

        subgraph Voyage["Voyage Module"]
            VoyageEntry["Module Entry Boundary"]
            VoyageDomain["Domain"]
            VoyageApplication["Application"]
            VoyageInfrastructure["Infrastructure"]
        end

        subgraph Payment["Payment Module"]
            PaymentEntry["Module Entry Boundary"]
            PaymentDomain["Domain"]
            PaymentApplication["Application"]
            PaymentInfrastructure["Infrastructure"]
        end

        subgraph Shipment["Shipment Module"]
            ShipmentEntry["Module Entry Boundary"]
            ShipmentDomain["Domain"]
            ShipmentApplication["Application"]
            ShipmentInfrastructure["Infrastructure"]
        end

        Host --- EntryNote
        EntryNote --> CommercialEntry
        EntryNote --> BookingEntry
        EntryNote --> PricingEntry
        EntryNote --> VoyageEntry
        EntryNote --> PaymentEntry
        EntryNote --> ShipmentEntry

        CommercialEntry --> CommercialApplication
        CommercialInfrastructure --> CommercialApplication --> CommercialDomain
        BookingEntry --> BookingApplication
        BookingInfrastructure --> BookingApplication --> BookingDomain
        PricingEntry --> PricingApplication
        PricingInfrastructure --> PricingApplication --> PricingDomain
        VoyageEntry --> VoyageApplication
        VoyageInfrastructure --> VoyageApplication --> VoyageDomain
        PaymentEntry --> PaymentApplication
        PaymentInfrastructure --> PaymentApplication --> PaymentDomain
        ShipmentEntry --> ShipmentApplication
        ShipmentInfrastructure --> ShipmentApplication --> ShipmentDomain
    end
```

The diagram intentionally shows one deployable application with explicit internal boundaries. The Host is shown as the technical runtime and composition boundary only, connecting conceptually to module entry boundaries rather than visually orchestrating business workflow across module Application layers. The modules are not shown as separate services, and no database or messaging topology is introduced at this stage.

---

## 4. Module Boundaries

This section defines the proposed internal module boundaries for the Modular Monolith. These are logical business modules, not yet decisions about assemblies, projects, schemas, APIs, or service boundaries.

### 4.1 Proposed Modules

The proposed module set is:

- Commercial
- Booking
- Pricing
- Voyage
- Payment
- Shipment

This mapping is accepted because each module owns a coherent domain model, a meaningful lifecycle or decision boundary, and a distinct set of invariants or business information. The modules also create disciplined dependency control and preserve the option of later extraction if operational evidence appears.

### 4.2 Commercial Module

**Business responsibility**

Commercial owns Customer existence for commercial purposes, Agreement terms, Agreement eligibility, and payment or credit commercial terms.

**Domain model owned**

Commercial owns the Commercial Relationship model, including the Agreement decision model and the Customer identity or existence concept as currently understood in scope.

**Aggregates / decision models owned**

- Agreement as a candidate Aggregate Root or domain decision model
- Customer commercial existence concept

Agreement is not promoted here to a definite Aggregate Root because the reviewed domain design did not establish that boundary conclusively.

**Information owned**

- Customer existence for commercial purposes
- Agreement terms
- Agreement validity and eligibility rules
- allowed routes, container restrictions, discounts, payment terms, and credit-related commercial terms

**Information referenced from other modules**

- Booking-request facts needed to evaluate Agreement eligibility

**What other modules must not access directly**

Other modules must not access or mutate Agreement internals, Commercial persistence state, or Customer commercial data structures directly.

**Candidate public contracts**

- Agreement eligibility result
- required commercial terms snapshot where genuinely needed
- commercial payment / credit terms result where supported by the Agreement model

**Why this is a useful module boundary**

This is a useful boundary because commercial-policy decisions are cohesive, have distinct language, and are authoritative for eligibility rules that Booking depends on but does not own. Keeping them separate prevents Booking or Payment from embedding Agreement logic.

**Possible future extraction reason**

Commercial could later justify extraction if Agreement policy becomes independently managed, requires separate release cadence, or serves multiple applications with distinct commercial-rule workloads.

### 4.3 Booking Module

**Business responsibility**

Booking owns the Booking lifecycle, transportation request state, `ContainerRequest` modelling, confirmation, and cancellation.

**Domain model owned**

Booking owns the Booking commitment model and its local lifecycle state.

**Aggregates / decision models owned**

- Booking Aggregate Root
- `ContainerRequest` as provisional Value Objects inside Booking

**Information owned**

- Booking identity
- Booking lifecycle state
- Origin and Destination as Booking understands them
- requested Voyage reference
- `ContainerRequest` data
- Quotation association
- confirmation and cancellation state

**Information referenced from other modules**

- `CustomerId`
- `AgreementId`
- `QuotationId`
- `VoyageId`
- authoritative outcomes about Agreement eligibility, Quotation validity, capacity, payment, deferred payment, or credit satisfaction

**What other modules must not access directly**

Other modules must not access Booking internal state transitions, mutate Booking persistence data directly, or treat Booking as the owner of Agreement, Quotation, Voyage capacity, Payment lifecycle, or Shipment lifecycle.

**Candidate public contracts**

- Booking creation capability
- Booking confirmation outcome
- confirmed-booking evidence
- Booking cancellation capability

**Why this is a useful module boundary**

This is a useful boundary because Booking is the central commercial commitment lifecycle, but it is not the owner of all upstream and downstream business decisions it depends on. Keeping Booking separate preserves that distinction and prevents it from becoming an oversized transactional model.

**Possible future extraction reason**

Booking could later justify extraction if it becomes the dominant scaling hotspot, requires separate release cadence, or is owned by a dedicated team responsible for commitment lifecycle behavior.

### 4.4 Pricing Module

**Business responsibility**

Pricing owns quotation calculation, priced commercial offer creation, quotation validity, expiration, and acceptance.

**Domain model owned**

Pricing owns the Pricing & Quotation model.

**Aggregates / decision models owned**

- Quotation as recommended Aggregate Root

**Information owned**

- Quotation identity
- price and currency
- price breakdown
- expiration and validity state
- acceptance state

**Information referenced from other modules**

- Customer, Agreement, route, Voyage, and container-demand inputs used for pricing decisions

**What other modules must not access directly**

Other modules must not mutate Quotation state directly, bypass validity rules, or access Pricing persistence structures as shared data.

**Candidate public contracts**

- Quotation calculation result
- Quotation validity result
- Quotation acceptance outcome

**Why this is a useful module boundary**

This is a useful boundary because pricing behavior is cohesive around commercial offer generation and validity rules. It has a clear lifecycle and different decision logic from Booking or Commercial, even though it consumes data from them.

**Possible future extraction reason**

Pricing could later justify extraction if quote calculation becomes computationally distinct, needs separate scaling, or follows an independent release cadence driven by pricing-rule changes.

### 4.5 Voyage Module

**Business responsibility**

Voyage owns Voyage information, capacity, capacity reservations, release behavior, and the no-overbooking invariant.

**Domain model owned**

Voyage owns the Voyage & Capacity model.

**Aggregates / decision models owned**

- Voyage as the current provisional Aggregate Root
- `CapacityReservation` as candidate child Entity

No separate `VoyageCapacity` Aggregate is introduced because current evidence does not require it.

**Information owned**

- Voyage identity and schedule information
- total and available capacity
- reservation and release state
- capacity-related business decisions

**Information referenced from other modules**

- `BookingId`
- capacity demand facts needed to reserve or release capacity

**What other modules must not access directly**

Other modules must not modify available capacity directly, create shared capacity entities, or bypass the no-overbooking consistency boundary.

**Candidate public contracts**

- Capacity reservation result
- Capacity release result
- capacity availability decision where genuinely needed

**Why this is a useful module boundary**

This is a useful boundary because the no-overbooking invariant requires strong local consistency under one authority. Separating Voyage protects that invariant from being diluted across Booking or Shipment logic.

**Possible future extraction reason**

Voyage could later justify extraction if reservation traffic needs distinct scaling, if operational fault isolation becomes necessary, or if schedule and capacity management acquire a separate operational lifecycle.

### 4.6 Payment Module

**Business responsibility**

Payment owns the settlement obligation, Payment lifecycle, and payment business outcome.

**Domain model owned**

Payment owns the Payment & Settlement model.

**Aggregates / decision models owned**

- Payment as candidate Aggregate Root

Technical duplicate-message detection is not part of the Domain Model definition here.

**Information owned**

- settlement obligation identity
- payment lifecycle state
- payment result and business outcome
- protection against repeated successful settlement of the same obligation

**Information referenced from other modules**

- `BookingId`
- settlement inputs and any authorized commercial payment terms required to process the obligation

**What other modules must not access directly**

Other modules must not mutate Payment lifecycle state directly, embed settlement rules inside their own models, or depend on technical callback-detection mechanisms as if they were domain concepts.

**Candidate public contracts**

- settlement outcome
- payment initiation capability where required by a use case

**Why this is a useful module boundary**

This is a useful boundary because payment outcome and settlement safety form a distinct lifecycle with failure modes and invariants that are separate from Booking confirmation. Keeping it isolated avoids leaking payment semantics into Booking or Commercial models.

**Possible future extraction reason**

Payment could later justify extraction if external provider integration, compliance constraints, scaling profile, or fault-isolation requirements become materially different from the rest of the application.

### 4.7 Shipment Module

**Business responsibility**

Shipment owns Shipment creation and Shipment operational lifecycle progression.

**Domain model owned**

Shipment owns the Shipment Execution model.

**Aggregates / decision models owned**

- Shipment as candidate Aggregate Root

Physical Container allocation remains deferred and is not pulled into this module yet.

**Information owned**

- Shipment identity
- Shipment operational lifecycle state
- Shipment creation and progression data

**Information referenced from other modules**

- `BookingId`
- authoritative evidence that a Booking is confirmed

**What other modules must not access directly**

Other modules must not mutate Shipment lifecycle state directly, allocate Physical Containers through Shipment assumptions, or embed Shipment progression logic inside Booking.

**Candidate public contracts**

- Shipment creation outcome
- Shipment progression capability

**Why this is a useful module boundary**

This is a useful boundary because Shipment is a downstream operational lifecycle that should remain distinct from commercial commitment and payment concerns. It depends on confirmed Booking evidence, but it owns its own execution model.

**Possible future extraction reason**

Shipment could later justify extraction if operational workflows require separate scaling, separate team ownership, or materially different SLA and runtime characteristics from commercial workflows.

### 4.8 Module Isolation Rules

The following rules apply across all modules:

1. A module owns its Domain Model.
2. Another module may not reference internal Domain types.
3. Another module may not directly access or mutate its persistence model.
4. No shared ORM entities across modules.
5. Cross-module references use IDs or contract data.
6. Module collaboration happens through explicit contracts.
7. Aggregate transactions remain inside the owning module.
8. Shared terminology does not imply shared Domain objects.
9. Shared technical primitives should be minimal.
10. Future Microservice extraction is an option, not a target.

These rules are the main enforcement mechanism for keeping the Modular Monolith aligned with DDD boundaries. If the rules hold, the modules remain meaningful internal boundaries rather than becoming namespaces around a shared model.

### 4.9 Cross-Module Contracts at This Stage

Cross-module contracts are defined only conceptually at this stage. The current architecture intentionally does not decide whether collaboration is synchronous or asynchronous, in-process or remote, request-response or event-driven.

The current conceptual contract surface includes:

- Commercial may expose Agreement eligibility results and required commercial terms snapshots where genuinely needed.
- Pricing may expose Quotation calculation results, Quotation validity results, and Quotation acceptance outcomes.
- Voyage may expose Capacity reservation results and Capacity release results.
- Payment may expose settlement outcomes.
- Booking may expose Booking confirmation outcomes and confirmed-booking evidence.
- Shipment may expose Shipment creation outcomes.

These are boundary contracts, not transport decisions. Their purpose is to make module collaboration explicit while deferring interaction design to later sections.

---

## 5. Context Map

This section defines the strategic DDD Context Map for the reviewed Bounded Contexts. The Context Map describes relationships between Bounded Contexts, their decision authority, dependency direction, and the kinds of information that cross those boundaries.

The Context Map is not:

- a network topology;
- a service diagram;
- a database diagram;
- an event topology;
- a module dependency graph.

Its purpose is to make model authority and cross-context dependency explicit without yet deciding transport, runtime interaction style, or technical integration mechanisms.

### 5.1 Purpose

The reviewed domain contains multiple meaningful Bounded Contexts:

- Commercial Relationship
- Booking
- Pricing & Quotation
- Voyage & Capacity
- Payment & Settlement
- Shipment Execution

The Context Map explains how these Bounded Contexts depend on one another at the business-boundary level. It clarifies which context is authoritative for which decision, why another context depends on that decision, and what kind of contract data may cross the boundary.

This matters because the Booking-centered workflow crosses multiple domain authorities, but that does not mean the models should be merged. The Context Map preserves the distinction between dependency and ownership.

### 5.2 Context Relationships

Only relationships clearly supported by the challenge and the reviewed Domain Design are documented here. Additional direct relationships are not introduced merely to make the map denser.

#### Commercial Relationship -> Booking

**Authoritative / Source Context**

Commercial Relationship

**Consuming / Dependent Context**

Booking

**Why the dependency exists**

Booking cannot create or progress a Booking commitment correctly unless authoritative commercial evidence exists about Customer existence, Agreement eligibility, and relevant Agreement terms.

**Business decision / information owned by the source context**

- Customer existence for commercial purposes
- Agreement eligibility
- Agreement commercial terms

**Information crossing the boundary**

- `CustomerId`
- `AgreementId`
- eligibility result or other authoritative eligibility evidence
- relevant commercial terms snapshot where genuinely needed by Booking

**What must not cross the boundary**

- internal Agreement domain objects
- internal Commercial Relationship decision logic
- direct mutation of Agreement or Customer commercial state by Booking

**Whether a formal strategic DDD relationship pattern is justified**

An authority and dependency relationship is clear, but no stronger strategic pattern is asserted yet.

#### Commercial Relationship -> Pricing & Quotation

**Authoritative / Source Context**

Commercial Relationship

**Consuming / Dependent Context**

Pricing & Quotation

**Why the dependency exists**

Pricing & Quotation may require Agreement-related commercial facts to calculate a commercially valid Quotation, including discounts, permitted routes or container constraints, and other applicable terms.

**Business decision / information owned by the source context**

- Agreement commercial terms
- commercial constraints relevant to pricing inputs
- any supported Agreement-based commercial facts consumed by pricing

**Information crossing the boundary**

- `CustomerId`
- `AgreementId`
- discount terms where applicable
- allowed route or container constraints where applicable
- relevant commercial terms snapshot needed for quotation calculation

**What must not cross the boundary**

- Agreement internal model
- Agreement decision logic copied into Pricing & Quotation
- direct mutation of Commercial Relationship state by Pricing & Quotation

**Whether a formal strategic DDD relationship pattern is justified**

An authority and dependency relationship is clear, but no stronger strategic pattern is asserted yet.

#### Booking -> Pricing & Quotation

**Authoritative / Source Context**

Booking

**Consuming / Dependent Context**

Pricing & Quotation

**Why the dependency exists**

Pricing & Quotation needs Booking request facts in order to calculate a Quotation, but Booking does not own price calculation, Quotation validity, or Quotation acceptance.

**Business decision / information owned by the source context**

- Booking request facts as Booking defines them
- the decision that a pricing request should be made for a given Booking state

**Information crossing the boundary**

- `BookingId`
- `CustomerId`
- `AgreementId`
- origin
- destination
- requested Voyage reference
- container demand

**What must not cross the boundary**

- Booking internal Aggregate behavior
- Quotation calculation logic inside Booking
- direct mutation of Quotation state by Booking other than through explicit cross-context contract interaction

**Whether a formal strategic DDD relationship pattern is justified**

A clear dependency exists in both directions across the broader business flow, but no stronger strategic pattern is asserted yet.

#### Pricing & Quotation -> Booking

**Authoritative / Source Context**

Pricing & Quotation

**Consuming / Dependent Context**

Booking

**Why the dependency exists**

Booking requires authoritative Quotation results and Quotation validity evidence for confirmation decisions, while Pricing & Quotation remains the owner of price, validity, expiration, and acceptance behavior.

**Business decision / information owned by the source context**

- price calculation
- Quotation validity
- Quotation acceptance outcome

**Information crossing the boundary**

- `QuotationId`
- quotation result
- quotation validity result
- quotation acceptance outcome

**What must not cross the boundary**

- Quotation internal domain objects imported into Booking
- price-calculation logic inside Booking
- direct mutation of Quotation internals by Booking

**Whether a formal strategic DDD relationship pattern is justified**

An authority and dependency relationship is clear, but no stronger strategic pattern is asserted yet.

#### Booking -> Voyage & Capacity

**Authoritative / Source Context**

Booking

**Consuming / Dependent Context**

Voyage & Capacity

**Why the dependency exists**

Voyage & Capacity needs Booking identity, requested Voyage, and capacity demand to evaluate reservation or release, but Booking does not own capacity availability or no-overbooking decisions.

**Business decision / information owned by the source context**

- the Booking request that needs capacity support
- Booking identity associated with the requested reservation or release

**Information crossing the boundary**

- `BookingId`
- requested Voyage reference
- capacity demand facts

**What must not cross the boundary**

- Booking mutating available capacity directly
- Booking importing Voyage & Capacity internal reservation model
- cross-context object graph navigation between Booking and Voyage state

**Whether a formal strategic DDD relationship pattern is justified**

A clear dependency exists in both directions across the broader business flow, but no stronger strategic pattern is asserted yet.

#### Voyage & Capacity -> Booking

**Authoritative / Source Context**

Voyage & Capacity

**Consuming / Dependent Context**

Booking

**Why the dependency exists**

Booking needs authoritative reservation, release, or capacity-availability outcomes before it can make its own confirmation or cancellation-related decisions.

**Business decision / information owned by the source context**

- capacity availability
- capacity reservation
- capacity release
- no-overbooking decision

**Information crossing the boundary**

- reservation result
- release result
- capacity availability outcome where genuinely needed

**What must not cross the boundary**

- internal Voyage Aggregate state imported into Booking
- direct manipulation of available capacity by Booking
- `CapacityReservation` internals exposed as Booking-owned structures

**Whether a formal strategic DDD relationship pattern is justified**

An authority and dependency relationship is clear, but no stronger strategic pattern is asserted yet.

#### Booking -> Payment & Settlement

**Authoritative / Source Context**

Booking

**Consuming / Dependent Context**

Payment & Settlement

**Why the dependency exists**

Payment & Settlement must know which Booking or settlement need is being processed, while Booking does not own settlement lifecycle or payment outcome. The relationship is limited to establishing or referencing the settlement need and consuming the resulting authoritative outcome.

**Business decision / information owned by the source context**

- the existence of a Booking-related settlement need where applicable

**Information crossing the boundary**

- `BookingId`
- settlement need reference or settlement initiation facts where applicable

**What must not cross the boundary**

- Booking embedding payment lifecycle logic
- Booking directly mutating Payment state
- premature resolution of H-09a, H-09b, or H-17 through the Context Map

**Whether a formal strategic DDD relationship pattern is justified**

A clear dependency exists in both directions across the broader business flow, but no stronger strategic pattern is asserted yet.

#### Payment & Settlement -> Booking

**Authoritative / Source Context**

Payment & Settlement

**Consuming / Dependent Context**

Booking

**Why the dependency exists**

Booking requires authoritative settlement outcome evidence for its own confirmation logic, while Payment & Settlement owns settlement lifecycle, success or failure outcome, and protection against repeated successful settlement.

**Business decision / information owned by the source context**

- settlement lifecycle
- successful or failed settlement outcome
- protection against repeated successful settlement of the same obligation

**Information crossing the boundary**

- settlement outcome
- payment status evidence where genuinely needed by Booking confirmation logic

**What must not cross the boundary**

- Payment internal domain objects imported into Booking
- payment retry policy assumptions used to resolve still-open hotspots
- direct mutation of Payment Aggregate state by Booking

**Whether a formal strategic DDD relationship pattern is justified**

An authority and dependency relationship is clear, but no stronger strategic pattern is asserted yet.

#### Booking -> Shipment Execution

**Authoritative / Source Context**

Booking

**Consuming / Dependent Context**

Shipment Execution

**Why the dependency exists**

Shipment Execution may only create a Shipment when authoritative evidence shows that the Booking is Confirmed. Shipment Execution depends on that fact, but it does not own Booking confirmation.

**Business decision / information owned by the source context**

- Booking confirmation
- confirmed-Booking evidence

**Information crossing the boundary**

- `BookingId`
- confirmed-Booking evidence

**What must not cross the boundary**

- Shipment Execution mutating Booking state
- Booking Aggregate internals copied into Shipment Execution
- cross-context Aggregate navigation between Shipment and Booking

**Whether a formal strategic DDD relationship pattern is justified**

An authority and dependency relationship is clear, but no stronger strategic pattern is asserted yet.

No additional direct Context relationship is asserted at this stage. In particular, direct relationships are not invented between non-Booking contexts unless the reviewed domain clearly requires them.

### 5.3 Strategic DDD Relationship Patterns

The reviewed domain clearly establishes several authority and dependency relationships between Bounded Contexts, but the evidence does not yet justify stronger formal strategic DDD relationship patterns such as Shared Kernel, Partnership, Anti-Corruption Layer, Open Host Service, or Published Language.

The following cautions apply:

- Shared Kernel is not justified because the reviewed design explicitly protects independent domain models and rejects shared domain objects across boundaries.
- Partnership is not justified because no jointly governed cross-context model or co-owned strategic process has been established.
- Anti-Corruption Layer is not asserted because there is not yet enough evidence that one context must defensively translate a foreign model to protect itself from semantic corruption.
- Open Host Service is not asserted because no explicit public protocol or integration surface has been designed yet.
- Published Language is not asserted because contract concepts exist, but their formal shared language and transport-independent shape are not yet designed.
- Separate Ways is not asserted for the core reviewed relationships because those contexts do depend on each other for key business decisions.

At this stage, the only safe statement is:

No stronger strategic pattern is asserted yet.

### 5.4 Context Map Diagram

The Context Map diagram is maintained in [context-map.md](diagrams/context-map.md). It shows the six reviewed Bounded Contexts and the authority and dependency relationships that are currently justified.

The diagram is intentionally a strategic map of domain boundaries. It does not show HTTP, messaging, databases, REST endpoints, process managers, Sagas, or deployment/runtime topology.

### 5.5 Boundary Protection

The Context Map depends on explicit boundary protection rules:

- Bounded Contexts exchange contract data, not internal Domain objects.
- Each context keeps its own model.
- Identical business words do not imply identical model objects.
- Cross-context IDs are references, not Aggregate navigation.
- No context may mutate another context's Aggregate directly.

These rules preserve the reviewed domain boundaries while still allowing necessary business collaboration across contexts.

---

## 6. Main Booking Sequence

This section designs the logical coordination of the main Booking fulfilment flow:

`AcceptQuotation -> ReserveCapacity -> ProcessPayment / ValidateCredit -> ConfirmBooking -> CreateShipment`

The purpose is to define how this cross-context workflow is coordinated without redesigning the Domain Model, collapsing Bounded Contexts, or choosing premature technical integration mechanisms.

### 6.1 Architectural Problem

This flow requires explicit coordination because it crosses multiple domain authorities:

- Pricing & Quotation
- Voyage & Capacity
- Commercial Relationship
- Payment & Settlement
- Booking
- Shipment Execution

Each authority owns its own business decision and its own Aggregate transaction boundary. The complete flow therefore must not be represented as:

- one Aggregate;
- one database transaction;
- one large Booking method;
- one chain where each downstream module knows and invokes the next module.

That constraint matters because each step is authoritative in a different context:

- Pricing & Quotation owns Quotation acceptance.
- Voyage & Capacity owns reservation and the no-overbooking decision.
- Commercial Relationship owns Agreement and commercial-term authority.
- Payment & Settlement owns settlement lifecycle and outcome.
- Booking owns Booking confirmation.
- Shipment Execution owns Shipment creation and Shipment lifecycle.

The full flow `AcceptQuotation -> ReserveCapacity -> ProcessPayment / ValidateCredit -> ConfirmBooking -> CreateShipment` therefore spans multiple local decisions rather than one atomic business operation.

To preserve those boundaries:

- Pricing must not invoke Voyage.
- Voyage must not invoke Payment.
- Payment must not invoke Booking.
- Booking Domain must not invoke Shipment.

If process knowledge were embedded in those domains, workflow coordination would leak into the wrong places and blur ownership of both domain decisions and failure handling.

### 6.2 Compare Coordination Options

#### Option A — Direct module-to-module workflow chaining

One possible approach is a direct chain such as:

`Pricing -> Voyage -> Payment -> Booking -> Shipment`

This looks simple at first, but it has clear costs:

- coupling increases because each module must know which workflow step comes next;
- workflow visibility decreases because no single place represents the full fulfilment process;
- failure handling becomes harder because stop points and already-committed state are spread across multiple modules;
- retry complexity increases because each module would need partial knowledge of whether and when the wider workflow should continue;
- responsibility leakage occurs because modules start carrying process knowledge that does not belong to their own domain authority;
- future extraction becomes harder because the chain embeds workflow dependencies directly into domain-facing module interactions;
- testability becomes worse because end-to-end process behavior is distributed across several modules instead of being coordinated explicitly.

Most importantly, a chained workflow spreads process knowledge across domain modules. Instead of each context owning its own business decision, each context starts to know part of the overall fulfilment sequence. That is the wrong boundary: the domain modules should own business decisions, while the cross-context workflow should be coordinated separately.

#### Option B — Explicit Process Manager

The alternative is an explicit Application-level Process Manager, here named:

`BookingFulfilmentProcessManager`

This Process Manager:

- is not an Aggregate;
- is not an Entity;
- is not a Bounded Context;
- is not a new business module;
- contains no core domain invariants owned by other contexts;
- does not mutate Aggregates directly;
- coordinates through explicit module contracts;
- remembers or derives workflow progress where necessary;
- determines the next process step from authoritative outcomes.

Its role is process coordination, not domain decision ownership.

Compared with direct chaining, this approach improves:

- coupling, because the sequence is centralized instead of distributed across domain modules;
- workflow visibility, because the fulfilment path is explicit in one coordination component;
- failure handling clarity, because stop points can be defined against authoritative outcomes;
- retry reasoning, because process advancement is coordinated in one place rather than leaked into multiple contexts;
- responsibility separation, because domain modules remain focused on their own decisions;
- future extraction readiness, because the workflow boundary is explicit rather than hidden inside module-to-module calls;
- testability, because the coordination logic can be verified independently of domain-internal invariants.

### 6.3 Candidate Decision

The candidate decision is to select the explicit Process Manager approach.

The `BookingFulfilmentProcessManager` should be placed conceptually in:

`Booking Module -> Application layer`

This location is justified because the workflow exists to advance the Booking commercial commitment through authoritative decisions owned elsewhere. Booking remains the central commitment lifecycle that the process is trying to advance toward `BookingConfirmed`, but Booking does not own Agreement eligibility, Quotation acceptance, capacity reservation, settlement outcome, or Shipment lifecycle.

The placement is therefore not justified by saying Booking owns all other domains. It is justified because:

- Commercial Relationship owns Agreement and commercial eligibility.
- Pricing & Quotation owns Quotation.
- Voyage & Capacity owns capacity.
- Payment & Settlement owns settlement.
- Shipment Execution owns Shipment lifecycle.
- Booking remains the central commitment lifecycle whose progression depends on those authoritative outcomes.

The Process Manager coordinates those decisions but does not own them. No separate Workflow Bounded Context or Workflow Module is introduced because there is no new business evidence requiring one.

### 6.4 Main Happy-Path Sequence

#### Step 1 — Accept Quotation

**Actor**

Customer

**Authority**

Pricing & Quotation

**Logical interaction**

`Customer -> AcceptQuotation`

Pricing & Quotation validates:

- quotation identity;
- expiration;
- acceptance rules.

If valid, the authoritative outcome is:

`QuotationAccepted`

Booking does not perform Quotation acceptance.

#### Step 2 — Start / Advance Booking Fulfilment

The `BookingFulfilmentProcessManager` observes or receives the authoritative `QuotationAccepted` outcome associated with the relevant Booking.

It then advances the fulfilment process.

At this stage, the architecture does not decide whether that outcome crosses the boundary through:

- a direct in-process call;
- a Domain Event;
- an Integration Event;
- a message broker.

The only conclusion here is that an authoritative outcome crosses the boundary and is used to advance process coordination.

#### Step 3 — Reserve Capacity

The Process Manager requests capacity reservation from Voyage & Capacity.

Conceptually:

`BookingFulfilmentProcessManager -> Voyage & Capacity -> ReserveCapacity`

The input is limited to contract information such as:

- `BookingId`
- `VoyageId`
- capacity demand

Voyage & Capacity owns:

- availability decision;
- reservation;
- no-overbooking invariant.

The authoritative outcomes are:

- `CapacityReserved`
- `CapacityReservationRejected`

The Process Manager must not modify Voyage capacity itself.

#### Step 4 — Determine Applicable Commercial Arrangement

The challenge supports three possibilities:

1. Immediate payment
2. Deferred payment
3. Credit-based confirmation

The exact owner and criteria for selecting the arrangement remain partially unresolved under H-09a, H-09b, and H-17.

This sequence therefore stays conservative. Where authoritative commercial terms are already available from Commercial Relationship, the Process Manager may consume those terms or an applicable arrangement result if such authority already exists.

This section does not introduce:

- a new PaymentArrangement Aggregate;
- a Credit Aggregate;
- deferred-payment approval rules;
- credit reservation rules.

#### Step 5A — Immediate Payment

If immediate payment applies, the Process Manager requests settlement processing or initiation from Payment & Settlement.

Conceptually:

`BookingFulfilmentProcessManager -> Payment & Settlement -> Process / initiate settlement`

Payment & Settlement owns:

- Payment lifecycle;
- settlement outcome;
- protection against repeated successful settlement.

The authoritative outcomes are:

- `PaymentSucceeded`
- `PaymentFailed`

This section does not decide technical callback handling, Inbox, Outbox, retry, DLQ, or provider protocol.

#### Step 5B — Credit-based Confirmation

If authoritative business rules indicate credit-based confirmation, the process is represented conservatively.

Commercial Relationship may provide:

- Agreement credit terms;
- existing commercial credit evidence where supported by the reviewed model.

The workflow may continue only once authoritative `CreditApproved` evidence exists.

The exact owner of that approval remains unresolved under H-17. This section does not invent where credit reservation, consumption, restoration, or concurrency lives.

#### Step 5C — Deferred Payment

Deferred payment remains explicitly unresolved.

This branch is represented only as:

`Deferred-payment condition -> unresolved business condition / hotspot H-09b`

No command or event is invented here to complete that branch.

#### Step 6 — Confirm Booking

The Process Manager may request Booking confirmation only after it has authoritative evidence for:

- eligible Agreement or other required commercial evidence;
- valid accepted Quotation;
- successful capacity reservation;
- applicable payment, credit, or deferred-payment condition satisfied.

Booking owns the decision:

`ConfirmBooking`

The Booking Aggregate validates its own transition. If successful, the authoritative outcome is:

`BookingConfirmed`

The Process Manager does not set Booking status directly.

#### Step 7 — Create Shipment

After authoritative `BookingConfirmed` evidence exists, the Process Manager requests Shipment creation.

Conceptually:

`BookingFulfilmentProcessManager -> Shipment Execution -> CreateShipment`

Shipment Execution owns:

- Shipment creation validity;
- Shipment lifecycle.

Shipment must verify or consume authoritative confirmed-Booking evidence.

If successful, the authoritative outcome is:

`ShipmentCreated`

If creation fails:

`ShipmentCreationFailed`

Under approved assumption A-10, `ShipmentCreationFailed` does not automatically revert `BookingConfirmed`. Recovery is deferred to Section 7.

### 6.5 Transaction Boundaries

Every state-changing Aggregate decision keeps its own local transaction boundary.

Conceptually:

```text
[Quotation acceptance transaction COMMIT]
        ↓
[Capacity reservation transaction COMMIT]
        ↓
[Payment / settlement transaction COMMIT]
        ↓
[Booking confirmation transaction COMMIT]
        ↓
[Shipment creation transaction COMMIT]
```

These are separate committed steps. They are not wrapped in one transaction, and this section does not introduce distributed transactions or two-phase commit.

### 6.6 Process Manager Responsibility

If the `BookingFulfilmentProcessManager` is selected, it may and may not do the following.

**May**

- track workflow progress;
- correlate `BookingId` and relevant outcome references;
- determine which process step is next based on authoritative outcomes;
- invoke explicit module capabilities;
- prevent the same workflow step from being advanced twice at the process-coordination level where required;
- stop and record a failed or waiting process state.

**Must not**

- calculate prices;
- determine Agreement eligibility;
- modify Voyage capacity;
- decide Payment success;
- bypass Booking invariants;
- create Shipment state directly;
- contain business rules belonging to another Bounded Context;
- directly access another module's persistence.

This section does not yet design the Process Manager database representation.

### 6.7 Sync vs Async

This section does not blindly label every interaction synchronous or asynchronous. The important distinction is between the logical requirement of the business flow and the later technical choice of transport mechanism.

The minimum architectural conclusions justified now are:

- Quotation acceptance requires an authoritative acceptance result before fulfilment can advance.
- Capacity reservation requires an authoritative reservation outcome before fulfilment can advance toward confirmation.
- Booking confirmation requires authoritative prerequisite outcomes before it may be attempted.
- Shipment creation requires authoritative confirmed-Booking evidence before it may be attempted.
- Payment may involve a later authoritative provider-related settlement outcome rather than an immediately final business outcome.

None of those logical conclusions automatically determines HTTP, messaging, in-process invocation, or any other transport mechanism.

Where transport-level sync or async cannot yet be selected without the reliability design, the final transport decision is deferred to Sections 7–8.

### 6.8 Failure Stop Points

Section 6 identifies where the happy path stops and which authoritative state already exists. It does not yet design compensation, retry, or recovery mechanisms.

**Quotation acceptance fails**

- The process stops before fulfilment advances.
- No accepted Quotation exists.

**Capacity reservation fails**

- `CapacityReservationRejected`
- Booking cannot continue toward confirmation.
- The accepted Quotation outcome may already exist.

**Payment fails**

- `PaymentFailed`
- Booking cannot confirm.
- Reserved-capacity consequence remains hotspot H-08.

**Credit is rejected**

- Credit-based progression stops.
- Booking cannot confirm.
- Credit lifecycle and concurrency remain hotspot H-17.

**Deferred-payment requirement is unresolved**

- The process stops in a waiting or unresolved state.
- Deferred-payment satisfaction remains hotspot H-09b.

**Booking confirmation fails**

- Booking remains unconfirmed.
- Earlier authoritative outcomes may already exist, such as accepted Quotation, reserved capacity, or payment outcome.
- Shipment creation must not occur.

**Shipment creation fails**

- `ShipmentCreationFailed`
- Booking remains `Confirmed` under A-10.
- Recovery is deferred to Section 7.

### 6.9 Sequence Diagram

The sequence diagram for this flow is maintained in [booking-sequence.md](diagrams/booking-sequence.md).

It shows the logical happy path and key branch points using Bounded Context names where domain authority matters. It is intentionally not a Microservice diagram and does not decide concrete transport or runtime infrastructure.

### 6.10 Important Open Questions

The following open questions remain unresolved and are preserved here:

- H-05 accepted Quotation validity after expiration
- H-07 Capacity Reservation expiration
- H-08 Capacity after Payment failure
- H-09a payment arrangement selection and ownership
- H-09b deferred-payment satisfaction
- H-10 Business Payment Retry
- H-11 Shipment creation failure recovery
- H-12 cancellation consequences
- H-13 refund / cancellation fee rules
- H-17 credit lifecycle / concurrency

Section 6 does not resolve them.

---

## 7. Consistency and Failure Handling

This section defines the consistency model, failure semantics, and logical recovery boundaries for the required Booking fulfilment flow. It explains how the architecture handles committed business decisions across multiple Bounded Contexts without collapsing them into one transaction and without introducing technical messaging reliability design prematurely.

### 7.1 Consistency Model

The reviewed consistency principle remains:

Each Aggregate protects its own strong-consistency boundary.

The end-to-end fulfilment process:

`AcceptQuotation -> ReserveCapacity -> Payment / Credit -> ConfirmBooking -> CreateShipment`

is not one transaction. Each state-changing decision commits independently.

The architecture distinguishes three ideas:

1. Local strong consistency
2. Cross-context process consistency
3. Compensation

**Local strong consistency** means one Aggregate protects its own invariants inside its own committed transaction. Examples include:

- Quotation acceptance
- Voyage capacity reservation
- Payment lifecycle transition
- Booking confirmation
- Shipment creation

**Cross-context process consistency** means the `BookingFulfilmentProcessManager` advances only from authoritative outcomes. It does not treat the entire fulfilment flow as one atomic unit; instead it coordinates a sequence of already-owned domain decisions.

**Compensation** means a new business action that semantically offsets an already committed action. A compensation is not a database rollback of another Aggregate's committed transaction.

This section does not introduce distributed transactions or two-phase commit.

### 7.2 Failure Analysis Format

Each failure scenario below is analyzed using the same structure:

1. Failure
2. Authority that detects or owns the decision
3. State already committed before failure
4. Required invariant
5. Immediate process outcome
6. Compensation, if justified
7. What must not happen
8. Remaining hotspot or assumption
9. Recovery ownership at the logical level

Not every failure has a compensation. Where business rules remain unresolved, no compensation is selected merely for completeness.

### 7.3 Failure 1 — Agreement Inactive or Expired

**Failure**

The Agreement is inactive or expired.

**Authority that detects / owns the decision**

Commercial Relationship is authoritative for Agreement eligibility.

**State already committed before failure**

For Booking creation, no Booking Aggregate should be committed if required Agreement eligibility fails before creation. For later revalidation under A-05, a Booking may already exist, but the later commitment step must not proceed using invalid commercial evidence.

**Required invariant**

Booking cannot be created or progressed using failed required Agreement eligibility.

**Immediate process outcome**

- If required eligibility fails before Booking creation, Booking creation is rejected.
- If later revalidation fails before a commitment step, the fulfilment workflow stops and does not continue using invalid Agreement evidence.

**Compensation, if justified**

No compensation can be selected here by default. If failure occurs before Booking creation, nothing downstream has committed. If failure occurs during later revalidation, the architecture must stop progression, but no automatic cancellation or replacement behavior is justified.

**What must NOT happen**

- no successful Booking creation if required eligibility failed first;
- no continued fulfilment using invalid Agreement evidence;
- no invented grace period, renewal, or replacement Agreement selection.

**Remaining hotspot / assumption**

- H-01 exact active or valid criteria
- H-03 which validations happen at creation versus later
- A-05 later revalidation may be required

**Recovery ownership at the logical level**

Commercial Relationship remains authoritative for the eligibility result. Process recovery at the fulfilment level is deferred until business rules for timing and subsequent action are clearer.

### 7.4 Failure 2 — Quotation Expires Before Acceptance

**Failure**

The Quotation is expired before acceptance is attempted.

**Authority that detects / owns the decision**

Pricing & Quotation owns Quotation validity and acceptance.

**State already committed before failure**

No accepted Quotation should be committed for this attempt.

**Required invariant**

Under reviewed derived behavior INV-05, `AcceptQuotation` on an already expired Quotation is rejected.

**Immediate process outcome**

- Quotation does not become accepted.
- Capacity is not reserved as a consequence of that failed acceptance.
- The fulfilment Process Manager does not advance.

**Compensation, if justified**

No compensation is needed because no downstream transaction has occurred.

**What must NOT happen**

- no accepted Quotation state from an expired Quotation;
- no capacity reservation triggered by failed acceptance;
- no fulfilment progression;
- no automatic re-quotation invented by architecture.

**Remaining hotspot / assumption**

- H-05 accepted Quotation validity after expiration
- H-18 validity beyond expiration criteria

**Recovery ownership at the logical level**

Pricing & Quotation owns the rejection. Any later business recovery such as re-quotation remains a separate business decision not selected here.

### 7.5 Failure 3 — Voyage Capacity Unavailable

**Failure**

Required Voyage capacity is unavailable.

**Authority that detects / owns the decision**

Voyage & Capacity owns availability and reservation.

**State already committed before failure**

The accepted Quotation may already exist. No capacity reservation should be committed for the failing attempt.

**Required invariant**

`ReserveCapacity` must either commit a valid reservation or reject without reducing available capacity.

**Immediate process outcome**

The authoritative outcome is:

`CapacityReservationRejected`

The process stops before payment and before Booking confirmation.

**Compensation, if justified**

No compensation is required because capacity was not reserved.

**What must NOT happen**

- no reduction of available capacity on rejected reservation;
- no payment progression;
- no Booking confirmation;
- no Booking or Process Manager mutation of capacity directly.

**Remaining hotspot / assumption**

No additional hotspot is needed to explain the rejection itself, though H-07 remains relevant for reservation expiration in successful reservation scenarios.

**Recovery ownership at the logical level**

Voyage & Capacity owns the rejection decision. The Process Manager owns stopping the wider fulfilment flow.

### 7.6 Failure 4 — Two Bookings Compete for Last Capacity

**Failure**

Two concurrent reservation attempts compete for the last available capacity.

**Authority that detects / owns the decision**

Voyage & Capacity, specifically the capacity-owning Aggregate transaction boundary.

**State already committed before failure**

At most one successful reservation may commit. The losing attempt must not commit a reservation.

**Required invariant**

`AvailableCapacity` must never become negative, and two concurrent requests for the last unit must not both succeed.

**Immediate process outcome**

Exactly one competing reservation commits. The losing request receives:

`CapacityReservationRejected`

or an equivalent authoritative failure result.

**Compensation, if justified**

No compensation is required for the losing request because no reservation committed for that attempt.

**What must NOT happen**

- two successful reservations for the last unit;
- negative available capacity;
- the Process Manager attempting to solve concurrency;
- no-overbooking enforced outside the capacity-owning consistency boundary.

**Remaining hotspot / assumption**

No new hotspot is required. The architectural requirement is clear even though implementation mechanics remain open.

**Recovery ownership at the logical level**

Voyage & Capacity owns the atomic reservation decision. The Process Manager reacts to the authoritative result but does not participate in concurrency control.

Logical implementation options such as optimistic concurrency, pessimistic locking, or atomic conditional update may all satisfy this requirement, but no concrete EF Core or persistence implementation is selected here.

### 7.7 Failure 5 — Payment Fails

**Failure**

The settlement attempt fails.

**Authority that detects / owns the decision**

Payment & Settlement owns the Payment outcome.

**State already committed before failure**

An accepted Quotation may already exist, and capacity may already have been successfully reserved.

**Required invariant**

`PaymentFailed` prevents Booking confirmation.

**Immediate process outcome**

The authoritative outcome is:

`PaymentFailed`

Booking must not confirm.

**Compensation, if justified**

No definitive compensation can be selected because H-08 remains unresolved. The architecture therefore must document both:

- known behavior: `PaymentFailed` prevents Booking confirmation;
- unknown behavior: whether the existing `CapacityReservation` is retained, immediately released, released after timeout, or released after explicit cancellation.

**What must NOT happen**

- no Booking confirmation after `PaymentFailed`;
- no silent decision that reserved capacity is automatically released;
- no collapse of Technical Payment Retry and Business Payment Retry into one concept.

**Remaining hotspot / assumption**

- H-08 capacity after Payment failure
- H-10 Business Payment Retry

Technical retry and Business Payment Retry remain distinct:

- Technical retry: same settlement obligation / technical execution
- Business retry: new attempt after business failure

**Recovery ownership at the logical level**

Payment & Settlement owns the failure outcome. Capacity consequences remain unresolved at the business level, and any later process recovery depends on H-08 and H-10.

### 7.8 Failure 6 — Duplicate Payment Callback

**Failure**

The same successful settlement outcome is delivered more than once.

**Authority that detects / owns the decision**

Responsibility is split across logical boundaries:

- Payment & Settlement: the same settlement obligation must not become successfully settled twice.
- Booking: the same successful Payment outcome must not cause Booking to transition to `Confirmed` multiple times.
- Process coordination: the same authoritative outcome must not advance the fulfilment step twice.

**State already committed before failure**

A successful settlement may already be committed once; Booking may or may not already be `Confirmed`.

**Required invariant**

One successful settlement obligation must lead to at most one effective Booking confirmation.

**Immediate process outcome**

Duplicate delivery must not produce duplicate effective business advancement.

**Compensation, if justified**

No compensation is justified. This is an idempotency requirement at multiple logical boundaries, not a compensation scenario.

**What must NOT happen**

- repeated successful settlement of the same settlement obligation;
- multiple effective Booking confirmations caused by duplicate delivery;
- multiple fulfilment-step advances from the same authoritative outcome;
- callback identity becoming mandatory Domain state.

**Remaining hotspot / assumption**

No new hotspot is required here, but technical reliability design is deferred to Section 8.

**Recovery ownership at the logical level**

Each logical boundary owns idempotent handling of its own state transition:

- Payment & Settlement for settlement success uniqueness
- Booking for confirmation uniqueness
- Process Manager for process-step advancement uniqueness

No Inbox table, callback table, Redis strategy, Kafka strategy, or deduplication schema is selected here.

### 7.9 Failure 7 — Shipment Creation Fails After Booking Confirmation

**Failure**

Shipment creation fails after Booking confirmation has already committed.

**Authority that detects / owns the decision**

Shipment Execution owns Shipment creation validity and failure.

**State already committed before failure**

Booking confirmation transaction has already committed.

**Required invariant**

Under accepted assumption A-10, `ShipmentCreationFailed` does not automatically revert `BookingConfirmed`.

**Immediate process outcome**

Booking remains `Confirmed`.

**Compensation, if justified**

No automatic compensation is justified. Booking confirmation is an authoritative committed business fact, and Shipment creation is a later independent Aggregate decision.

**What must NOT happen**

- no automatic cancellation of Booking;
- no automatic "unconfirming" of Booking;
- no masquerading of Shipment failure as rollback of Booking confirmation.

**Remaining hotspot / assumption**

- A-10 Shipment failure does not undo confirmation
- H-11 Shipment creation failure recovery

**Recovery ownership at the logical level**

Shipment recovery remains a later logical recovery concern. Possible recovery categories can be identified without selecting one:

- retry Shipment creation
- operational intervention
- another explicit recovery action

This is a forward-recovery scenario, not transaction rollback.

### 7.10 Failure 8 — Booking Cancelled After Capacity Reservation

**Failure**

Booking is cancelled after capacity has already been reserved.

**Authority that detects / owns the decision**

Booking owns the cancellation decision. Voyage & Capacity owns the actual release of reserved capacity.

**State already committed before failure**

Booking exists, and capacity reservation may already have committed.

**Required invariant**

Under accepted assumption A-08, cancellation releases unused reserved capacity.

**Immediate process outcome**

The logical compensation is:

`BookingCancelled -> request ReleaseCapacity`

Voyage & Capacity remains authoritative for the actual release.

**Compensation, if justified**

Yes. `ReleaseCapacity` is justified as a compensating business action for previously reserved unused capacity.

**What must NOT happen**

- no rollback of the previous `ReserveCapacity` database transaction;
- no Process Manager mutation of Voyage capacity directly;
- no invented refund behavior;
- no invented Payment cancellation behavior;
- no invented cancellation fee rules;
- no invented credit restoration behavior.

**Remaining hotspot / assumption**

- A-08 cancellation releases unused reserved capacity
- H-12 cancellation states and consequences
- H-13 refund and fee rules

If Payment or credit has already occurred, those consequences remain unresolved unless directly supported by reviewed assumptions.

**Recovery ownership at the logical level**

Booking owns cancellation, the Process Manager may coordinate the compensation, and Voyage & Capacity owns the actual `ReleaseCapacity` transaction.

### 7.11 Compensation Principles

The architecture follows these explicit compensation principles:

1. Never rollback another Aggregate's committed transaction.
2. Use a compensating business action only when business semantics justify it.
3. Compensation is owned by the domain that owns the affected state.
4. The Process Manager coordinates compensation but does not perform the domain mutation.
5. Not every failure has a compensation.

Example:

`BookingCancelled -> Process Manager requests ReleaseCapacity -> Voyage & Capacity performs ReleaseCapacity`

Examples where no compensation is selected:

- expired Quotation before acceptance: nothing downstream committed;
- capacity unavailable: reservation never committed;
- `PaymentFailed`: capacity consequence remains unresolved under H-08;
- `ShipmentCreationFailed`: Booking is not rolled back under A-10.

### 7.12 Process Manager Failure States

At the logical level, the Process Manager may distinguish states such as:

- progressing
- waiting
- stopped / failed
- completed

No detailed process-state machine is required here.

The Process Manager must not be treated as the source of truth for:

- Quotation acceptance
- capacity reservation
- Payment
- Booking status
- Shipment state

Those remain authoritative in their owning contexts.

The Process Manager may retain references to authoritative outcomes so the workflow can determine whether a step already occurred. Its persistence representation is intentionally not designed here.

### 7.13 Failure Matrix

| Failure | Authority | Already committed | Process result | Compensation | Open question |
| --- | --- | --- | --- | --- | --- |
| Inactive / expired Agreement | Commercial Relationship | None before Booking creation, or existing Booking before later revalidation | creation rejected or progression stopped | none selected | H-01, H-03 |
| Quotation expired before acceptance | Pricing & Quotation | no accepted Quotation for this attempt | acceptance rejected; fulfilment does not advance | none | H-05, H-18 |
| Capacity unavailable | Voyage & Capacity | accepted Quotation may already exist | `CapacityReservationRejected`; stop before payment/confirmation | none | no new hotspot required |
| Concurrent last-capacity race | Voyage & Capacity | at most one reservation may commit | one success, one rejection | none for losing request | implementation mechanism deferred |
| Payment failure | Payment & Settlement | accepted Quotation and possibly reserved capacity | `PaymentFailed`; no Booking confirmation | unresolved | H-08, H-10 |
| Duplicate payment callback | Payment & Settlement, Booking, Process Manager | successful settlement may already exist; Booking may already be confirmed | no duplicate effective progression | none; idempotent handling required | technical design deferred to Section 8 |
| Shipment creation failure after confirmation | Shipment Execution | `BookingConfirmed` already committed | Booking remains `Confirmed` | no rollback compensation | H-11, A-10 |
| Booking cancellation after capacity reservation | Booking and Voyage & Capacity | Booking and reservation may already be committed | cancellation triggers capacity-release request | `ReleaseCapacity` justified under A-08 | H-12, H-13, A-08 |

### 7.14 Consistency Guarantees

The architecture must provide the following guarantees.

**Explicit / Required Guarantees**

- Booking cannot be created when creation-required Agreement eligibility fails, and cannot pass a later step that requires revalidated Agreement eligibility when that revalidation fails.
- Two concurrent Bookings must not both reserve the last available capacity.
- Booking cannot confirm when required Payment conditions have failed.
- Duplicate Payment callback delivery must not cause duplicate effective Booking confirmation.
- Shipment can only be created from confirmed Booking evidence.

For Agreement eligibility, this is stated conservatively. It does not imply that Agreement must be revalidated on every Booking transition. H-03 remains unresolved.

**Derived Guarantees**

- Accepting an already expired Quotation is rejected under INV-05, which is derived expected behavior rather than an explicit source requirement.
- Available capacity never becomes negative under INV-12, which is a derived implication of the explicit no-overbooking requirement.

**Assumption-Dependent Guarantees**

- Booking cancellation releases unused reserved capacity under A-08.
- Shipment creation failure does not automatically undo Booking confirmation under A-10.

A-08 and A-10 are candidate-approved assumptions, not explicit source requirements.

### 7.15 Still Unresolved

The following remain unresolved where applicable:

- H-01 Agreement active / valid meaning
- H-03 validation timing
- H-05 accepted Quotation expiration semantics
- H-07 Capacity Reservation expiration
- H-08 capacity after Payment failure
- H-09a arrangement selection
- H-09b deferred payment
- H-10 Business Payment Retry
- H-11 Shipment recovery
- H-12 cancellation states and consequences
- H-13 refunds / fees
- H-17 credit lifecycle
- H-18 Quotation validity criteria

Section 7 does not resolve business hotspots through architectural guesses.

---

## 8. Reliability Strategy

This section defines the technical reliability strategy for the already-reviewed Modular Monolith and the approved `BookingFulfilmentProcessManager` workflow. It addresses at-least-once delivery, idempotent consumers, Outbox, retries, failed-message handling, correlation, versioning, and duplicate Payment callbacks without introducing distributed infrastructure unless it is justified.

### 8.1 Reliability Goal

The current architectural situation is:

- the system is a Modular Monolith;
- each Aggregate transaction commits independently;
- cross-module workflow coordination is performed by `BookingFulfilmentProcessManager`.

The reliability problem is therefore not:

"How do we make the entire Booking workflow one transaction?"

The problem is:

"How do we reliably continue a multi-transaction business process after individual authoritative decisions have committed?"

The required reliability properties are:

- committed business state must not be lost because process continuation fails;
- duplicate delivery must not create duplicate business effects;
- transient technical failures may be retried safely;
- business failures must not be converted into technical retries;
- process progress must be recoverable after application restart;
- downstream processing must remain traceable.

This section does not introduce distributed transactions or two-phase commit.

### 8.2 Delivery Semantics

The selected delivery semantic for durable asynchronous messages and outcomes is:

At-least-once delivery.

End-to-end exactly-once delivery is explicitly rejected.

A message may therefore be delivered more than once. Correctness is achieved through:

- at-least-once delivery;
- idempotent processing;
- local atomic transactions.

The business result may be described as:

effectively-once business effects

but not:

exactly-once message delivery.

That distinction matters. The architecture does not promise that a durable message is physically delivered once; it promises that repeated delivery does not create repeated effective business side effects.

### 8.3 Transactional Outbox

The selected strategy for reliable continuation after a committed Aggregate decision is the Transactional Outbox pattern wherever a committed local decision must reliably cause later cross-module or asynchronous processing.

The critical rule is:

Aggregate state change
+
Outbox record

must be committed in the same local database transaction.

Conceptually:

```text
BEGIN LOCAL TRANSACTION

    mutate Aggregate

    persist Aggregate

    persist Outbox message

COMMIT

Later:

Outbox Dispatcher
    -> delivers message
    -> marks / records successful dispatch
```

This prevents the dual-write failure in which Aggregate state commits but the process crashes before the corresponding message is delivered.

For the current Modular Monolith, the Outbox may be consumed by a durable background dispatcher and delivered to an in-process module handler. Future evolution may replace that delivery adapter with a message broker without changing Domain ownership.

Not every Domain Event must become an Integration Event. Only events that need to cross a module boundary or reliably continue an asynchronous process require durable delivery.

### 8.4 Domain Events vs Integration Events

This architecture explicitly distinguishes Domain Events, Integration Events, and durable internal process or application continuation messages.

**Domain Event**

- belongs to the owning Domain Model;
- expresses something that happened inside that domain;
- may remain internal to the module.

**Integration Event**

- is a stable cross-module contract;
- carries only information required across the boundary;
- must not expose internal Aggregate objects;
- may be persisted in the Outbox for reliable delivery.

**Durable internal process / application continuation message**

- may remain inside the owning module;
- is used when process continuation must survive a crash after commit;
- is not automatically an Integration Event merely because it is durable.

They are not equivalent by default. A Domain Event may cause the Application layer to produce an Integration Event when cross-module communication is justified. A Transactional Outbox may therefore persist more than one kind of durable application message: a stable cross-module Integration Event, or a durable internal continuation message used to resume in-module process coordination safely after restart.

The full Event Catalog is not designed in this section.

### 8.5 Hybrid Interaction Model

The selected logical sync/async strategy is intentionally hybrid.

Synchronous in-process module contracts are preferred when:

- the caller needs an immediate authoritative decision;
- the operation is local to the same Modular Monolith;
- asynchronous delivery provides no reliability or business benefit.

Durable asynchronous continuation is justified when:

- the originating transaction has already committed;
- later work must survive process crashes;
- the outcome may naturally arrive later;
- repeated delivery must be tolerated.

Using the reviewed Booking flow:

**Quotation Acceptance**

Customer acceptance may execute synchronously in Pricing & Quotation. The Quotation transaction commits acceptance. If fulfilment continuation must survive a crash after acceptance, an Integration Event representing the authoritative `QuotationAccepted` outcome may be recorded in the Outbox in that same local transaction. The Process Manager then consumes the durable outcome. No network call is implied by this architectural choice.

**Capacity Reservation**

Once the Process Manager is advancing the workflow, `ReserveCapacity` may use a synchronous in-process Voyage module contract because an immediate authoritative reservation result is required. Voyage remains responsible for the atomic capacity decision.

However, repeated invocation caused by retry or Process Manager recovery must not reserve capacity twice for the same workflow operation. A stable operation or message identity is required for technical idempotency. This does not invent a new business invariant such as "one Booking may only ever have one reservation."

**Payment**

Payment initiation may be requested synchronously. Final settlement outcome may arrive asynchronously from the external Payment provider.

Conceptually:

`Initiate settlement -> possibly pending -> external provider callback / result -> PaymentSucceeded or PaymentFailed`

The Payment outcome should be made durably available to fulfilment coordination after the local Payment transaction commits.

**Booking Confirmation**

Once required authoritative evidence exists, `ConfirmBooking` may be an in-process module call. Booking alone owns the confirmation transaction. If confirmation succeeds and later Shipment creation must survive process failure, the Booking transaction should persist:

- committed `BookingConfirmed` state; and
- a durable Outbox continuation record where required.

The `BookingFulfilmentProcessManager` can then resume and invoke the explicit Shipment module capability. If an event is exposed across the Booking -> Shipment boundary, that cross-module contract may be an Integration Event. The durable continuation record used to resume the in-module Process Manager is not automatically an Integration Event.

**Shipment Creation**

Post-confirmation progression should be recoverable after Booking has already committed. The Process Manager may consume the durable `BookingConfirmed` outcome and request Shipment creation. Shipment creation remains its own local transaction.

Repeated delivery or retry must not accidentally create duplicate effective Shipment creation for the same workflow operation. Technical operation identity should be used where necessary. H-16 is not resolved here as a business rule for idempotency purposes.

**Cancellation Compensation**

Under A-08:

`BookingCancelled -> Process Manager -> ReleaseCapacity`

Because Booking cancellation and capacity release are separate committed transactions, the compensation request must survive application failure. A durable `BookingCancelled` outcome through the Outbox is therefore justified. `ReleaseCapacity` processing must tolerate duplicate delivery.

### 8.6 Process Manager Durability

Section 6 selected `BookingFulfilmentProcessManager`. Its workflow progress must now be treated as durably recoverable.

A purely in-memory Process Manager is insufficient because the process may span:

- several independent transactions;
- external Payment completion;
- application restarts;
- duplicate message delivery.

The selected strategy is:

Durable Process Manager progress.

The Process Manager may persist minimal coordination information such as:

- `ProcessInstanceId`
- `BookingId`
- current or last completed process step
- references to authoritative outcomes
- waiting / stopped / completed status
- correlation information

It must not duplicate authoritative domain state. In particular it must not store its own authoritative copy of:

- Payment status
- available capacity
- Quotation validity
- Booking status
- Shipment lifecycle

It stores coordination and checkpoint information only.

An important crash scenario is:

capacity reservation commits successfully
but
the application crashes before the Process Manager records progression.

After recovery, the same logical step may be attempted again. Therefore the downstream operation must be idempotent using the same stable operation identity.

This is not solved by extending one transaction across Process Manager and Voyage.

### 8.7 Idempotency Model

Idempotency is defined at three levels.

#### 1. Domain Idempotency

The owning Aggregate prevents invalid repeated state transitions.

Examples:

- an already `Succeeded` Payment must not become successfully settled again;
- an already `Confirmed` Booking must not be effectively confirmed again.

External message identifiers are not required inside Domain Models unless they are genuine domain concepts.

#### 2. Consumer / Message Idempotency

A durable message may be delivered multiple times. A consumer may therefore record:

`MessageId + Consumer identity`

or an equivalent technical deduplication key.

The deduplication decision and the local state change should be atomic when needed.

The technical deduplication key itself must also have a concurrency-safe uniqueness guarantee at the consumer boundary. Two concurrent deliveries of the same message must not both pass "not already processed" and both acquire processing ownership.

Architectural requirement:

same consumer
+
same technical delivery identity
-> at most one processing owner

The exact persistence implementation is deferred. The important point is the guarantee, not the mechanism.

Conceptually:

```text
BEGIN LOCAL TRANSACTION

    check / record message processing identity
    perform local Application / Aggregate operation
    persist local state
    persist resulting Outbox message if required

COMMIT
```

The concrete table schema is intentionally not designed here.

#### 3. Operation Idempotency

When a Process Manager retries an explicit module capability after an unknown technical outcome, it must reuse the same stable operation identifier.

Examples may include:

- `ProcessInstanceId + workflow step identity`
- another stable `OperationId`

This prevents a technical retry from accidentally creating a second business side effect.

The technical `OperationId` is not turned into a Domain concept unless business meaning justifies it.

### 8.8 Payment Callback Reliability

Duplicate Payment callback delivery is a required challenge scenario and is handled explicitly.

For:

`External provider -> duplicate callback delivery`

the Payment integration adapter must:

1. authenticate or validate the provider callback as appropriate;
2. identify the delivery or provider operation using a stable technical key;
3. process duplicate delivery idempotently;
4. invoke Payment state transition only when it has not already been effectively processed;
5. atomically persist the resulting Payment state and any Outbox event that must continue the workflow.

Provider callback identity is not made part of the Payment Domain Model unless there is a business reason.

For a duplicate-prone external Payment callback, the following technical effects must be committed atomically where required:

- processed callback, Inbox, or deduplication identity;
- Payment Aggregate state transition;
- resulting Outbox message such as `PaymentSucceeded`.

Conceptually:

```text
BEGIN LOCAL TRANSACTION

    check technical callback / delivery identity

    if already processed:
        return idempotent no-op

    record processed identity

    perform Payment Aggregate transition

    persist Payment

    persist resulting Outbox message

COMMIT
```

The processed callback identity remains Infrastructure or Application technical state. It does not become part of the Payment Domain Model unless it has genuine business meaning.

The technical callback or message deduplication identity must also be protected by a concurrency-safe atomic uniqueness guarantee at the consumer boundary. Two concurrent deliveries of the same callback must not both pass the "not already processed" check and both acquire processing ownership.

The exact persistence implementation remains deferred. The required guarantee is:

same consumer
+
same technical delivery identity
-> at most one processing owner

This prevents split outcomes such as:

- Payment state commits but deduplication marker does not commit;
- deduplication marker commits but Payment state does not commit.

A duplicate callback should produce a successful no-op or equivalent idempotent technical response rather than another business transition.

`PaymentSucceeded` may later be delivered more than once to the Process Manager. That consumer must also be idempotent.

Protection therefore exists at multiple boundaries:

- provider callback -> Payment integration boundary
- `PaymentSucceeded` delivery -> Process Manager
- `ConfirmBooking` request -> Booking boundary

This layered idempotency prevents one duplicated external callback from becoming multiple Booking confirmations.

### 8.9 Outbox and Inbox / Deduplication

The selected production-side strategy is:

Transactional Outbox.

For consumption, an Inbox or processed-message pattern is used only where at-least-once delivery or duplicate external delivery makes it necessary.

An Inbox is not required for every synchronous in-process call.

A consumer-side durable deduplication record is justified for:

- durable asynchronous Integration Events;
- duplicate-prone provider callbacks;
- workflow steps where replay could create duplicate side effects.

Outbox and Inbox solve different problems:

- Outbox: "Did the committed producer state reliably produce the message?"
- Inbox / deduplication: "Has this consumer already applied this message?"

They must not be merged conceptually.

### 8.10 Retry Policy

Retry is selected only for technical transient failures.

Examples include:

- temporary database connectivity failure;
- temporary external Payment provider unavailability;
- transient timeout;
- temporary dispatcher delivery failure.

The strategy is:

- bounded retries;
- backoff;
- jitter where appropriate.

Exact retry counts and durations are intentionally not fixed here.

Authoritative business rejection is not a technical retry candidate.

Examples that are not technical retry candidates:

- `AgreementIneligible`
- `QuotationExpired`
- `CapacityReservationRejected`
- `PaymentFailed` as a business outcome
- `CreditRejected`
- invalid Booking transition

This section therefore distinguishes technical retry from business recovery.

H-10 remains preserved: Business Payment Retry after `PaymentFailed` is unresolved.

### 8.11 Unknown Outcome Problem

A technical timeout after calling an operation may leave the caller unsure whether the operation committed.

Example:

`Process Manager -> ReserveCapacity`

timeout occurs.

The caller cannot safely assume the reservation failed.

The selected strategy is:

- reuse the same `OperationId`;
- safely retry or query the authoritative outcome where appropriate;
- rely on the target boundary's idempotency.

The caller must not create a second reservation using a new operation identity.

The same principle applies to external Payment initiation where the provider supports idempotency keys.

### 8.12 DLQ / Failed Message Handling

The challenge requires DLQ strategy to be addressed, but the current Modular Monolith does not introduce Kafka or RabbitMQ solely for that purpose.

The selected strategy is a durable failed-message or quarantine mechanism for messages that repeatedly fail technical processing.

Conceptually:

`Outbox / durable message -> bounded technical retries -> repeated failure -> Failed Message / Quarantine state -> operational visibility / intervention`

If a broker is introduced later, this role may be implemented by a traditional DLQ.

This failed-message or quarantine storage is for technical processing failure. It is not for normal business outcomes such as:

- `PaymentFailed`
- `CapacityReservationRejected`
- `AgreementIneligible`

A business rejection is a valid processed result, not a poisoned message.

### 8.13 Correlation and Causation

The architecture requires technical message metadata including at minimum:

- `MessageId`
- `CorrelationId`
- `CausationId`
- `OccurredAt`
- `MessageType` / `EventName`
- `Version`
- `Producer` / `Source`

Business identifiers such as:

- `BookingId`
- `PaymentId`
- `QuotationId`

remain payload or contract references where needed.

Definitions:

- `MessageId` = identity of one durable message
- `CorrelationId` = identity used to trace the wider business or process flow
- `CausationId` = `MessageId` of the message or operation that directly caused this one

`BookingId` is not used as the only `CorrelationId` by definition. One Booking may participate in more than one process or operation.

Correlation should be generated or propagated across:

`HTTP request -> module invocation -> Outbox -> Process Manager -> downstream module -> resulting message`

### 8.14 Event Versioning

This section distinguishes two versioning concerns.

**1. Integration Event versioning**

Integration Events are stable cross-module contracts and must be versioned deliberately.

The preferred strategy is backward-compatible additive change where possible. Consumers should tolerate additional optional fields.

For breaking semantic or structural changes:

- introduce a new major contract version; or
- introduce a new event contract.

The meaning of an existing Integration Event must not be silently changed.

**2. Durable internal continuation-message evolution**

Durable internal process or application continuation messages are not Integration Events merely because they are persisted in the Outbox.

However, they may survive application deployments. Newer application code must therefore remain able to:

- deserialize;
- interpret; or
- explicitly migrate or reject safely

older persisted durable continuation-message versions.

The requirement here is persisted-message compatibility, not cross-module contract stability. Internal continuation messages are not turned into public cross-module contracts.

Domain Events that are purely transient and never durably persisted or exposed outside the module may evolve with the owning module more freely. But once a message is durably persisted and can survive deployment, its persisted representation requires deliberate evolution handling.

### 8.15 Ordering

The architecture does not require global message ordering.

Consumers must not depend on a universal total order across the system.

Where ordering matters for one Aggregate or process, the strategy should use:

- Aggregate or process version;
- expected process step;
- authoritative current state

to detect stale or invalid progression.

The Process Manager should not move backwards because an older message is redelivered.

No distributed ordering infrastructure is introduced.

### 8.16 Observability

Reliability mechanisms must be observable.

At the architecture level, structured logs and operational metrics are required for:

- `MessageId`
- `CorrelationId`
- `ProcessInstanceId`
- `BookingId` where relevant
- message type
- retry count
- failed-message / quarantine state
- Outbox backlog
- Process Manager waiting / failed state

No specific observability vendor is selected.

The goal is that an operator can answer:

"What happened to Booking X and why did its fulfilment process stop?"

### 8.17 Reliability Failure Examples

#### Scenario A

Booking confirmation commits.

Application crashes before Shipment creation.

Required result:

- a durable `BookingConfirmed` continuation record remains available through the Outbox;
- after restart, dispatcher or Process Manager resumes;
- Shipment creation is attempted;
- no Booking rollback occurs.

#### Scenario B

Payment provider sends `PaymentSucceeded` callback twice.

Required result:

- first callback -> valid Payment transition -> durable `PaymentSucceeded` outcome;
- second callback -> idempotent no-op.

If `PaymentSucceeded` itself is delivered twice:

- the Process Manager does not advance twice;
- Booking does not become effectively confirmed twice.

#### Scenario C

Capacity reservation commits.

Process crashes before Process Manager checkpoint is saved.

After restart:

- the same workflow operation may be attempted again using the same stable `OperationId`;
- Voyage & Capacity must not reserve another capacity unit because of the technical retry.

#### Scenario D

Outbox dispatcher fails repeatedly because of a technical consumer error.

Required result:

- bounded retry;
- then durable failed-message or quarantine state;
- with operational visibility.

This is not reinterpreted as a business failure.

### 8.18 What Is Not Being Selected

This architecture does not currently require:

- Kafka
- RabbitMQ
- distributed event broker
- exactly-once message delivery
- distributed transactions
- two-phase commit
- Event Sourcing
- global ordering
- Saga framework

The Process Manager is an explicit workflow coordinator but does not require a Saga framework.

Transactional Outbox does not imply Microservices.

Inbox or deduplication does not imply a message broker.

### 8.19 Future Broker Extraction Path

The future evolution path is:

Current:

`Aggregate transaction -> Outbox -> durable dispatcher -> in-process boundary handler`

Possible future extraction:

`Aggregate transaction -> same Outbox concept -> broker publisher -> message broker -> remote consumer`

The architecture intends to preserve:

- boundary contracts;
- `MessageId`;
- `CorrelationId`;
- versioning;
- idempotent consumer expectations.

while changing the delivery mechanism.

This migration is not claimed to be free. Future broker or service extraction may still require changes in:

- serialization;
- deployment;
- network failures;
- observability;
- schema compatibility;
- operational ownership;
- eventual consistency windows.

Broker operations and independent consumer deployment also become relevant operational concerns in that future shape.

### 8.20 Reliability Summary Table

| Concern | Selected strategy | Reason |
| --- | --- | --- |
| Delivery semantics | At-least-once | practical durable delivery |
| Duplicate delivery | Idempotent consumers | required for correctness |
| Producer atomicity | Transactional Outbox | avoids DB/message dual-write |
| Consumer dedupe | Inbox / processed-message where needed | prevents repeated effects |
| Process recovery | Durable Process Manager checkpoints | workflow spans transactions/restarts |
| Retry | Bounded technical retry | transient failures only |
| Poison processing | Failed-message / quarantine; DLQ if broker later | operational recovery |
| Correlation | `MessageId` + `CorrelationId` + `CausationId` | traceability |
| Versioning | Explicit durable-message / Integration Event versioning | supports contract and persisted-message evolution |
| Ordering | No global ordering | rely on local/process state |

### 8.21 Still Unresolved Business Questions

Reliability design must not resolve business hotspots. The following remain unresolved:

- H-07 Capacity Reservation expiration
- H-08 capacity after Payment failure
- H-09a arrangement selection
- H-09b deferred payment satisfaction
- H-10 Business Payment Retry
- H-11 Shipment business recovery
- H-12 cancellation consequences
- H-13 refunds / fees
- H-17 credit lifecycle

Technical retry must not be used to answer these business questions.

---

## 9. Architectural Decisions and Trade-offs

This section summarizes the major architecture decisions already established in Sections 1–8. The goal is not to introduce new architecture, but to restate the selected approaches, their trade-offs, and the conditions under which they should be revisited.

### 9.1 Decision Record Format

Architecture decisions in this document are evaluated using:

1. Problem / context
2. Selected approach
3. Rejected or deferred alternative
4. Benefit
5. Cost / risk
6. Revisit condition

A good architecture decision includes both benefits and costs. No selected approach here is presented as universally best; each one is justified against the current challenge scope, current evidence, and current unresolved questions.

### 9.2 ADR-01 — Modular Monolith

**Problem / context**

The domain contains multiple meaningful Bounded Contexts and independent Aggregate consistency boundaries, but the challenge provides no evidence requiring runtime distribution.

**Selected approach**

Modular Monolith with explicit internal business-module boundaries.

Internal modules:

- Commercial
- Booking
- Pricing
- Voyage
- Payment
- Shipment

The selected position is:

Microservice-ready, not Microservice-first.

Also:

Bounded Context != Microservice.

**Rejected or deferred alternative**

Microservices are rejected for now.

The current evidence does not require:

- independent deployment;
- independent scaling;
- separate team ownership;
- process-level fault isolation;
- separate technology stacks;
- independent operational lifecycle.

**Benefits**

- preserves domain boundaries;
- simpler deployment;
- easier local development;
- easier testing;
- lower operational complexity;
- Aggregate transactions remain local;
- supports future extraction through boundary discipline.

**Costs / risks**

- whole application deploys together;
- accidental module coupling is possible;
- developers may bypass contracts;
- shared-database temptation exists;
- later extraction becomes harder if boundaries erode.

**Revisit condition**

Revisit when:

- independent scaling becomes necessary;
- separate deployment cadence emerges;
- module-specific SLA or fault isolation is required;
- separate team ownership emerges;
- workload characteristics materially diverge.

### 9.3 ADR-02 — Lightweight Hexagonal Architecture

**Problem / context**

Domain logic must remain independent from delivery, persistence, messaging, and external-provider technology, but ceremonial abstraction would add unnecessary complexity.

**Selected approach**

Lightweight Hexagonal Architecture inside each business module.

Conceptual dependency:

```text
Infrastructure
    -> Application
    -> Domain
```

Driving adapters invoke Application.

Application coordinates use cases.

Domain owns business rules.

Infrastructure implements technical concerns.

Selected abstraction rule:

An abstraction should exist only when it:

1. protects Domain from technology;
2. expresses a meaningful module or Bounded Context boundary; or
3. provides meaningful testability.

**Rejected or deferred alternative**

Ceremonial Hexagonal or Clean Architecture where interfaces and layers are introduced mechanically for every class is rejected.

**Benefits**

- technology-independent Domain;
- testability;
- explicit boundaries;
- future infrastructure replacement.

**Costs / risks**

- additional types and indirection;
- unnecessary abstractions if applied mechanically;
- architecture can become harder to navigate if over-layered.

**Revisit condition**

If a module becomes trivial enough that a layer adds no value, simplify it.

If infrastructure complexity increases, stronger ports and adapters may become justified.

### 9.4 ADR-03 — Explicit Process Manager

**Problem / context**

The fulfilment workflow crosses:

Pricing
-> Voyage
-> Payment / Commercial
-> Booking
-> Shipment

Embedding workflow progression inside individual domain modules would distribute process knowledge and increase coupling.

**Selected approach**

`BookingFulfilmentProcessManager`

located conceptually in:

`Booking Module -> Application layer`

It coordinates authoritative outcomes but owns none of the participating domain decisions.

**Rejected or deferred alternative**

Direct module-to-module workflow chaining such as:

`Pricing -> Voyage -> Payment -> Booking -> Shipment`

is rejected.

No new Workflow Bounded Context is introduced now.

**Benefits**

- workflow visibility;
- centralized coordination logic;
- clearer failure stop points;
- easier testing;
- domain modules remain focused on their own decisions;
- better future extraction boundary.

**Costs / risks**

- Process Manager introduces explicit process state;
- durable coordination is required;
- it can become an orchestration "god object" if domain rules leak into it.

**Mitigation**

The Process Manager must not:

- calculate prices;
- decide Agreement eligibility;
- modify capacity directly;
- decide Payment success;
- bypass Booking invariants;
- create Shipment domain state directly.

**Revisit condition**

If workflow becomes trivial, direct application coordination may be enough.

If multiple unrelated business processes emerge, reconsider whether coordination belongs in separate application components or another explicit process boundary.

### 9.5 ADR-04 — Local Aggregate Transactions

**Problem / context**

The main Booking flow crosses several Aggregate and Bounded Context authorities.

**Selected approach**

Each Aggregate owns its own local strong-consistency transaction.

Examples:

- Quotation acceptance transaction
- Capacity reservation transaction
- Payment transaction
- Booking confirmation transaction
- Shipment creation transaction

**Rejected or deferred alternative**

One transaction around the entire Booking fulfilment workflow is rejected.

Distributed transactions and two-phase commit are also rejected.

**Benefits**

- Aggregate boundaries remain meaningful;
- invariant ownership stays local;
- lower coupling;
- easier future extraction;
- avoids distributed transaction complexity.

**Costs / risks**

- partial progress can exist;
- later steps may fail after earlier steps commit;
- recovery and compensation become necessary;
- eventual process consistency must be handled explicitly.

**Revisit condition**

Do not widen the transaction merely because workflow spans multiple steps.

Only reconsider an Aggregate boundary if new business invariants require strong consistency over data currently separated.

### 9.6 ADR-05 — Compensation Instead of Cross-Aggregate Rollback

**Problem / context**

A later business failure may occur after an earlier Aggregate transaction has already committed.

**Selected approach**

Use explicit compensating business actions only where business semantics justify them.

Example under A-08:

`BookingCancelled -> ReleaseCapacity`

`ReleaseCapacity` is:

- a new Voyage & Capacity transaction;
- not rollback of the original `ReserveCapacity` transaction.

**Rejected or deferred alternative**

Rolling back previously committed state across Aggregate boundaries is rejected.

**Benefits**

- aligns recovery with business semantics;
- preserves local transaction boundaries;
- makes failure handling explicit.

**Costs / risks**

- compensation may itself fail;
- compensation rules require actual business evidence;
- intermediate states remain visible.

**Important limitation**

Not every failure has compensation.

Examples:

- expired Quotation before acceptance -> no compensation;
- capacity reservation rejected -> no compensation;
- `PaymentFailed` -> capacity consequence remains H-08;
- `ShipmentCreationFailed` -> Booking remains `Confirmed` under A-10.

No additional compensation is invented here.

**Revisit condition**

Only when new business evidence justifies a new compensating action or changes the semantics of an existing one.

### 9.7 ADR-06 — Hybrid Synchronous / Durable Asynchronous Interaction

**Problem / context**

Not every module interaction has the same latency or reliability needs.

**Selected approach**

Hybrid interaction model.

Prefer synchronous in-process contracts when:

- immediate authoritative result is required;
- caller and callee are inside the same Modular Monolith;
- asynchronous processing provides no meaningful benefit.

Use durable asynchronous continuation when:

- originating transaction has already committed;
- continuation must survive application crash or restart;
- outcome naturally arrives later;
- duplicate delivery must be tolerated.

Examples of potential synchronous interaction:

- Agreement eligibility decision
- `ReserveCapacity`
- `ConfirmBooking`

Examples of potential durable continuation:

- `QuotationAccepted` starting fulfilment
- asynchronous Payment outcome
- `BookingConfirmed` continuation toward Shipment
- `BookingCancelled` continuation toward `ReleaseCapacity`

**Rejected or deferred alternative**

The following are rejected:

- synchronous-only architecture;
- event-driven-everything architecture.

**Benefits**

- lower complexity for immediate decisions;
- durability where actually required;
- avoids artificial eventual consistency.

**Costs / risks**

- two interaction styles must be understood;
- developers must know which semantics apply;
- inconsistent use could make the workflow hard to reason about.

**Revisit condition**

If modules become remote services, more interactions may require asynchronous or network-aware contracts.

### 9.8 ADR-07 — Transactional Outbox Without Broker-First Design

**Problem / context**

A committed Aggregate change may need reliable process continuation.

The architecture must avoid:

database commit succeeds
but
message or continuation is lost.

**Selected approach**

Transactional Outbox.

Aggregate state and Outbox record commit atomically in the same local transaction.

Current delivery:

`Outbox -> durable dispatcher -> in-process handler`

**Rejected or deferred alternative**

Introducing Kafka or RabbitMQ only to provide durable internal messaging is rejected for the current scope.

**Benefits**

- closes producer dual-write gap;
- supports crash recovery;
- works inside the current Modular Monolith;
- creates future broker extraction path.

**Costs / risks**

- Outbox backlog must be managed;
- dispatcher requires operational monitoring;
- duplicate delivery remains possible;
- persisted messages require evolution and version handling.

**Important limitation**

Transactional Outbox does not provide exactly-once delivery.

**Revisit condition**

Introduce a broker only when operational or runtime requirements justify it, such as:

- extracted services;
- independent consumer deployment;
- higher fan-out;
- external integration needs;
- independent scaling.

### 9.9 ADR-08 — At-Least-Once + Idempotency

**Problem / context**

Durable message delivery and retry may produce duplicates.

**Selected approach**

At-least-once delivery
+
idempotent processing
+
local atomic transactions

Target outcome:

effectively-once business effects.

**Rejected or deferred alternative**

Claiming end-to-end exactly-once message delivery is rejected.

Required idempotency layers:

- Domain idempotency;
- Consumer / Message idempotency;
- Operation idempotency.

Examples:

- duplicate Payment callback -> no second successful settlement;
- duplicate `PaymentSucceeded` delivery -> Process Manager does not advance twice;
- `ReserveCapacity` unknown timeout -> retry with same `OperationId`.

**Benefits**

- realistic delivery semantics;
- recovery from transient failure;
- avoids false exactly-once guarantees.

**Costs / risks**

- every duplicate-sensitive consumer needs correct idempotency;
- technical deduplication must be concurrency-safe;
- message identities and `OperationId`s must be managed correctly.

**Revisit condition**

Exactly-once transport features from a future broker may be used as an optimization where available, but domain correctness must still not depend on transport-level exactly-once guarantees.

### 9.10 ADR-09 — Business Failure vs Technical Failure

**Problem / context**

Retry and DLQ mechanisms can accidentally reinterpret valid business outcomes as infrastructure failures.

**Selected approach**

Explicit distinction.

Business outcomes include:

- `AgreementIneligible`
- `QuotationExpired`
- `CapacityReservationRejected`
- `PaymentFailed`
- `CreditRejected`

These are processed outcomes.

They are not:

- technical retry candidates;
- poisoned messages;
- DLQ entries.

Technical transient failures may receive:

- bounded retry;
- backoff;
- jitter where appropriate.

Repeated technical processing failure may enter:

- failed-message / quarantine state;
- future broker DLQ if a broker exists.

**Rejected or deferred alternative**

Treating valid business outcomes as infrastructure failures is rejected.

**Benefits**

- technical infrastructure does not invent business behavior;
- retries remain safe and understandable;
- operations teams can distinguish broken processing from normal rejection.

**Costs / risks**

- failure classification must be explicit;
- incorrect classification can cause harmful retries or lost recovery.

**Revisit condition**

Retry counts and backoff timing are implementation and operational tuning decisions and may change without changing the business model.

### 9.11 ADR-10 — No Global Message Ordering

**Problem / context**

Asynchronous delivery can arrive more than once or out of the expected physical delivery sequence.

**Selected approach**

Do not require global message ordering.

Where order matters, use:

- Aggregate version;
- process version;
- expected process step;
- authoritative current state.

**Rejected or deferred alternative**

Distributed total ordering infrastructure is rejected.

**Benefits**

- simpler reliability model;
- lower infrastructure complexity;
- avoids unnecessary coupling between unrelated processes.

**Costs / risks**

- consumers must detect stale messages;
- handlers cannot assume physical delivery order equals business order.

**Revisit condition**

If a future isolated business capability truly requires strict ordering, solve it within the narrowest justified partition or process boundary rather than introducing global ordering.

### 9.12 ADR-11 — Durable Message Versioning

**Problem / context**

Durable messages can survive deployment and Integration Events may become long-lived module contracts.

**Selected approach**

Two separate evolution strategies.

Integration Events:

- deliberate contract versioning;
- backward-compatible additive changes where possible;
- new major version or contract for breaking changes.

Durable internal continuation messages:

- persisted-message compatibility across deployment;
- newer versions must deserialize, interpret, migrate, or reject older persisted versions safely.

**Rejected or deferred alternative**

Treating all durable internal messages as public Integration Events is rejected.

Silently changing message meaning is also rejected.

**Benefits**

- safer deployment;
- better future extraction readiness;
- durable Outbox records do not become deployment hazards.

**Costs / risks**

- compatibility must be tested;
- old message formats may need support during migration.

**Revisit condition**

Retention strategy and migration mechanics may be refined during implementation and operations.

### 9.13 Deferred Decisions

The following important architecture and implementation choices are intentionally not yet selected:

- concrete persistence technology or topology beyond Domain independence;
- one database vs module-specific persistence boundaries;
- database schema strategy;
- EF Core mapping details;
- concrete concurrency implementation for Voyage capacity;
- concrete Outbox / Inbox schema;
- exact retry counts and timeout values;
- concrete observability platform;
- concrete external Payment provider;
- message broker;
- service extraction.

Section 1.14 remains the canonical complete list of unresolved business hotspots.

Section 9 does not resolve, close, or reinterpret any hotspot from Section 1.14.

The hotspot list below contains only those most directly relevant to the architectural decisions summarized in Section 9:

- H-01 Agreement active / valid meaning
- H-03 validation timing
- H-05 accepted Quotation expiration semantics
- H-07 Capacity Reservation expiration
- H-08 capacity after Payment failure
- H-09a arrangement selection
- H-09b deferred payment satisfaction
- H-10 Business Payment Retry
- H-11 Shipment recovery / business recovery
- H-12 cancellation states and consequences
- H-13 refunds / fees
- H-17 credit lifecycle
- H-18 Quotation validity criteria

Deferring a decision is intentional when current requirements do not provide enough evidence to justify committing to it.

### 9.14 Decision Summary Matrix

| Decision | Selected | Rejected / Deferred | Main Trade-off | Revisit Trigger |
| --- | --- | --- | --- | --- |
| Architecture style | Modular Monolith | Microservices deferred | simpler operations vs shared deployment unit | independent scaling / deployment / ownership pressures |
| Internal module architecture | Lightweight Hexagonal Architecture | ceremonial layering rejected | Domain protection vs extra indirection | layers stop adding value or infra complexity grows |
| Workflow coordination | `BookingFulfilmentProcessManager` | direct module chaining rejected | explicit coordination vs durable process state | workflow becomes trivial or multiple distinct processes emerge |
| Transaction model | local Aggregate transactions | one workflow-wide transaction; distributed tx deferred | clean boundaries vs partial progress | only if new invariants require wider consistency |
| Compensation | explicit business compensation where justified | cross-Aggregate rollback rejected | semantic recovery vs visible intermediate states | new business evidence for compensation rules |
| Interaction model | hybrid sync + durable async | sync-only; async-everything rejected | fit-for-purpose semantics vs two styles to reason about | more remote interactions or service extraction |
| Producer reliability | Transactional Outbox | broker-first internal messaging deferred | closes dual-write gap vs Outbox backlog / dispatcher ops | fan-out, extraction, external integration, scaling |
| Delivery semantics | at-least-once + idempotency | exactly-once claim rejected | realistic reliability vs duplicate-handling burden | future transport optimization, not correctness dependency |
| Failure classification | business vs technical separated | treating business rejections as retry / DLQ | safer operations vs classification discipline | implementation / ops tuning of retry boundaries |
| Message ordering | no global ordering | distributed total ordering rejected | lower complexity vs stale-message checks | narrow capability with proven strict-order need |
| Message versioning | explicit durable-message / Integration Event evolution | silent meaning change; all durable messages as public contracts | safer deployment vs compatibility support burden | retention and migration policy refinement |
| Broker strategy | no broker required today | Kafka / RabbitMQ deferred | lower current complexity vs fewer broker features today | extracted services, independent consumers, higher fan-out |

### 9.15 Final Architecture Position

The final architecture position is:

- DDD-based Modular Monolith;
- six explicit business modules;
- Lightweight Hexagonal Architecture;
- local Aggregate consistency;
- explicit `BookingFulfilmentProcessManager`;
- compensation rather than distributed rollback;
- hybrid synchronous / durable asynchronous interaction;
- Transactional Outbox;
- at-least-once + idempotency;
- no broker required today;
- Microservice-ready through boundary discipline.

This architecture optimizes for the current evidence and challenge scope while preserving explicit conditions under which major decisions should be revisited.
