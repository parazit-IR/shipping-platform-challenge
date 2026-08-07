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

> **Placeholder — intentionally not designed yet.**

---

## 4. Module Boundaries

> **Placeholder — intentionally not designed yet.**

---

## 5. Context Map

> **Placeholder — intentionally not designed yet.**

---

## 6. Main Booking Sequence

> **Placeholder — intentionally not designed yet.**

---

## 7. Consistency and Failure Handling

> **Placeholder — intentionally not designed yet.**

---

## 8. Reliability Strategy

> **Placeholder — intentionally not designed yet.**

---

## 9. Architectural Decisions and Trade-offs

> **Placeholder — intentionally not designed yet.**
