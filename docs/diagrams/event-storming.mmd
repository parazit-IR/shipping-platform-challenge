# Big Picture Event Storming — Booking Lifecycle
 
**Sources used (only these two):**
 
1. Backend Architecture Challenge — Domain-Driven Design and Event-Based Architecture (original challenge document)
2. `requirements-analysis.md` — Candidate-Approved Requirements Analysis
**Facilitation stance.** This is a *Big Picture* level model. It records business language, decisions, and unknowns. It deliberately does **not** propose microservices, modules, databases, classes, frameworks, or deployment boundaries. "Candidate Aggregate" here means *the business decision owner* — the thing that says yes or no — not an implementation type. "Candidate Bounded Context" means *a language and model boundary discovered on the wall*, not a unit of deployment or data ownership.
 
**Non-override rule.** Every classification in `requirements-analysis.md` is carried forward as-is. Where the analysis says *open question*, this model shows a hotspot and does not resolve it. Where it says *assumption* or *provisional*, this model labels it as such and does not promote it to a requirement.
 
---
 
## 0. Legend
 
### 0.1 Classification markers
 
| Marker | Meaning |
| --- | --- |
| **E** | **Explicit requirement** — directly stated in the challenge |
| **D** | **Derived behavior** — logically required or strongly implied by an explicit rule; not separately stated |
| **A** | **Accepted assumption** — adopted to make the solution coherent; carries an `A-xx` identifier from the analysis |
| **P** | **Provisional rule** — proposed by the challenge for implementation/testing, not confirmed as a business definition |
| **C** | **Challenge-required capability** — a capability the challenge requires the design to support and reason about, without stating it as a standalone business definition |
| **Q** | **Open question / hotspot** — requires business clarification; intentionally unresolved |
 
### 0.2 Sticky-note vocabulary
 
| Sticky | Meaning in this model |
| --- | --- |
| Actor | Who or what initiates the command |
| Command | Imperative intent |
| Candidate Aggregate | The business decision owner that accepts or rejects the command and protects the invariant |
| Domain Event | Past-tense business fact that occurred |
| Policy | Reactive business rule, always phrased `When [Event], then [Command]` |
| External System | A party outside the modelled business capability |
| Business Rule / Invariant | A condition that must hold, carried from the analysis as `INV-xx` / `BR-xx` |
| Hotspot | A disagreement, unknown, or unresolved decision, carried as `H-xx` |
 
### 0.3 Command vocabulary
 
**Mandated commands (from the naming rules, used verbatim):**
`CreateBooking`, `ValidateAgreement`, `AddContainerRequest`, `RequestQuotation`, `CalculateQuotation`, `AcceptQuotation`, `ReserveCapacity`, `InitiatePayment`, `ValidateCredit`, `ConfirmBooking`, `CreateShipment`
 
**Derived commands (introduced by this model to make the eight failure scenarios expressible — flagged as derived, not as new requirements):**
`CancelBooking`, `ReleaseCapacity`, `ProcessPaymentCallback`
 
Booking cancellation is in the mandated Event Storming scope (challenge §7) and is failure scenario 8, so `CancelBooking` is required to model the wall. `ReleaseCapacity` exists only because of accepted assumption **A-08**. `ProcessPaymentCallback` exists only because "a payment callback is delivered more than once" is an explicit failure scenario.
 
**No `ExpireQuotation` command exists in this model.** The challenge defines an expiration date on a Quotation and an explicit failure scenario in which the Quotation expires before acceptance, but it does not define expiry as a business command anyone issues. Expiry is therefore modelled as *time passing* producing the business fact `QuotationExpired`, and equivalently as a validity check performed by the Quotation decision owner when `AcceptQuotation` arrives. Both readings are shown; neither introduces a command.
 
**Deferred payment has no command.** Only `InitiatePayment` (immediate payment) and `ValidateCredit` (credit-based confirmation) are grounded in the mandated vocabulary. Deferred payment is left as an open question — see **H-09b** — and no placeholder command is asserted for it.
 
### 0.4 Event vocabulary
 
**Mandated events (used verbatim):**
`BookingCreated`, `AgreementValidated`, `ContainerRequestAdded`, `QuotationRequested`, `QuotationCalculated`, `QuotationAccepted`, `CapacityReserved`, `PaymentSucceeded`, `CreditApproved`, `BookingConfirmed`, `ShipmentCreated`
 
**Derived failure facts (past tense, introduced only to express the eight required failure scenarios):**
`AgreementValidationFailed`, `QuotationExpired`, `QuotationAcceptanceRejected`, `CapacityReservationRejected`, `PaymentFailed`, `ShipmentCreationFailed`, `BookingCancelled`, `CapacityReleased`
 
**Derived processing outcome (not classified as a Domain Event):**
`DuplicatePaymentCallbackIgnored` — retained on the wall because it makes the duplicate-callback failure scenario legible, but classified as a *derived processing outcome*, not a Domain Event. **This does not imply that `DuplicatePaymentCallbackIgnored` will become a persisted or published Domain or Integration Event.** The business rules it illustrates are INV-09 (duplicate payment processing must not charge twice) and INV-10 (duplicate callbacks must not confirm the Booking twice); those rules stand on their own regardless of whether this outcome is ever named in a later design.
 
---
 
## 1. Chronological Happy Path Event Storming Table
 
Cells reference IDs defined in §1.1 (rules), §1.2 (policies), §4 (hotspots), and the analysis §9 (assumptions).
 
| # | Step | Actor | Command | Decision owner / Candidate Aggregate | Domain Event | Policy | External System | Business Rule / Invariant | Candidate Bounded Context | Hotspot | Relevant accepted assumption |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | Create Booking *(customer intent)* | Customer *(organization requesting transportation; may act through a sales representative — role not defined by the challenge)* | `CreateBooking` | Candidate Aggregate **Booking** — receives the intent and requires creation validation to pass before any Booking exists | *(none yet — `BookingCreated` is emitted only at the end of step 2, after validation succeeds)* | *(no policy — human-initiated; what follows is the creation-validation sequence CVS-01, **not** a Policy)* | — | INV-01 **E** — the Customer must exist; A-03 **A**; Draft may carry no Container Requests **A** (A-01); Draft may carry no Quotation reference **A** (A-02) | Candidate Context: Booking | H-01, H-02, H-03 | A-01, A-02, A-03 |
| 2 | Validate Agreement *(creation validation)* | System *(Create Booking command handling)* — a step inside handling the `CreateBooking` command, not a human action and not a reaction to an event | `ValidateAgreement` | Candidate Aggregate **Agreement** — sole owner of *Agreement eligibility* (the analysis combines "active" and "valid" into one eligibility rule) | `AgreementValidated`, **then** `BookingCreated` | *(no Policy — see CVS-01, a creation precondition sequence)* | — | INV-02 **E** with ambiguous terminology; A-03 **A**; A-04 **A** (allowed routes / allowed Container types) | Candidate Contexts: Commercial Agreement → Booking | H-01, H-02, H-03 | A-03, A-04 |
| 3 | Add Container Requests | Customer | `AddContainerRequest` *(issued once per Container Request)* | Candidate Aggregate **Booking** — Container Requests are Customer demand recorded on the Booking | `ContainerRequestAdded` | *(no upstream policy — human-initiated, repeatable)* | — | BR-06 **E** (type, size, quantity, weight); A-04 **A** (Agreement may restrict Container types); A-06 **A** (changing a pricing input invalidates an existing Quotation) | Candidate Context: Booking | H-04, H-15 | A-01, A-04, A-06, A-11 |
| 4 | Request Quotation | Customer | `RequestQuotation` | Candidate Aggregate **Booking** — decides it is complete enough to be priced | `QuotationRequested` | *(no upstream policy — human-initiated)* | — | INV-03 **E** — at least one Container Request before quotation | Candidate Context: Booking | H-04 | A-01 |
| 5 | Calculate Price | System *(Pricing process)* — triggered by POL-02 | `CalculateQuotation` | Candidate Aggregate **Quotation** — owns price, currency, breakdown, expiration | `QuotationCalculated` | POL-02 | — | BR-04 **E** — inputs are Customer, Agreement, origin, destination, Voyage, Container type, Container quantity; output must carry price, currency, price breakdown, expiration date | Candidate Context: Pricing & Quotation | H-18 | A-02, A-04, A-06 |
| 6 | Accept Quotation | Customer | `AcceptQuotation` | Candidate Aggregate **Quotation** — checks its own validity at the moment of acceptance, which is where an already-expired Quotation is refused; candidate Aggregate **Booking** records the acceptance | `QuotationAccepted` | POL-03 *(notification of the priced offer to the Customer; acceptance itself is human)* | — | INV-04 **E**; INV-05 **D** — acceptance of an already expired Quotation is rejected | Candidate Contexts: Pricing & Quotation → Booking | H-05, H-18 | — |
| 7 | Reserve Voyage Capacity | System *(Booking process)* — triggered by POL-04 | `ReserveCapacity` | Candidate Aggregate **Voyage Capacity** — candidate sole owner of the no-overbooking invariant | `CapacityReserved` | POL-04 | — | INV-06 **E**; INV-07 **E** including under concurrency; INV-12 **D** (available capacity must not go negative); A-07 **A** all-or-nothing | Candidate Context: Voyage & Capacity | H-06, H-07 | A-07 |
| 8a | Process Payment — **immediate payment arrangement** | System *(Payment process)* — triggered by POL-05; settlement performed by the Customer against the provider | `InitiatePayment` | Candidate Aggregate **Payment** — owns the settlement lifecycle and the no-duplicate-charge rule | `PaymentSucceeded` | POL-05 | **External Payment Provider** *(the challenge names a real gateway implementation as a non-goal)* | BR-08 **E**; INV-08 **E**; INV-09 **E** — technical retry must not charge twice | Candidate Context: Payment & Settlement | H-08, H-09a, H-10 | A-09 |
| 8b | Validate Credit — **credit-based confirmation arrangement** | System *(Booking / Agreement process)* — triggered by POL-06 | `ValidateCredit` | Candidate Aggregate **Agreement** *(credit limit and payment terms are Agreement terms)* — the decision owner is contested, see H-17 | `CreditApproved` | POL-06 | — | BR-08 **E** — an Agreement may allow immediate payment, deferred payment, **or** credit-based confirmation, and these are three distinct arrangements; INV-08 **E** | Candidate Contexts: Commercial Agreement ↔ Payment & Settlement *(boundary unresolved)* | H-09a, H-17 | — |
| 8c | **Deferred payment arrangement — UNRESOLVED BRANCH** | *(none asserted)* | *(none asserted)* | *(none asserted)* | *(none asserted)* | *(none — this branch has no Policy; see §1.2b)* | *(none asserted)* | BR-08 **E** establishes that deferred payment exists as a third arrangement distinct from credit. **What satisfies its requirements is unspecified**, so nothing beyond the branch itself is modelled and no placeholder command is invented | *(none asserted)* | **H-09b** | — |
| 9 | Confirm Booking | System *(Booking process)* — triggered by POL-07 or POL-08 | `ConfirmBooking` | Candidate Aggregate **Booking** — owns the commercial commitment and the confirmation preconditions | `BookingConfirmed` | POL-07, POL-08 | — | INV-02 revalidated at confirmation **A** (A-05); INV-04 **E**; INV-06 **E**; INV-08 **E**; INV-10 **E** — duplicate callbacks must not confirm twice; INV-13 **P** — a Cancelled Booking cannot be confirmed | Candidate Context: Booking | H-05, H-09a, H-09b, H-19 | A-05, A-09 |
| 10 | Create Shipment | System *(Operations process)* — triggered by POL-09 | `CreateShipment` | Candidate Aggregate **Shipment** — owns operational execution of a confirmed Booking | `ShipmentCreated` | POL-09 | — | INV-11 **E** — a Shipment can only be created for a confirmed Booking; BR-11 **E** — physical Container allocation *may* follow confirmation (capability, not mandatory outcome) | Candidate Context: Shipment / Operational Execution | H-11, H-15, H-16 | A-10, A-11 |
 
### 1.1 Business rules referenced above
 
Carried unchanged from `requirements-analysis.md` §2 and §4.
 
| ID | Statement | Classification |
| --- | --- | --- |
| BR-04 | Quotation is calculated from Customer, Agreement, origin, destination, Voyage, Container type, Container quantity; and contains price, currency, price breakdown, expiration date | **E** |
| BR-06 | Each Container Request includes type, size, quantity, weight | **E** |
| BR-08 | An Agreement may permit immediate payment, deferred payment, or credit-based confirmation | **E** |
| BR-11 | Physical Containers *may* be allocated after confirmation — explicit capability, not a mandatory outcome | **E** |
| BR-12 | The design must support and reason about Booking cancellation, including cancellation after Voyage capacity has been reserved | **C** — challenge-required capability, *not* a standalone explicit business definition |
| INV-01 | A Booking cannot be created unless the referenced Customer exists | **E** |
| INV-02 | A Booking must reference an eligible (active *and* valid) Agreement | **E**, terminology ambiguous → H-01 |
| INV-03 | At least one Container Request before quotation can be requested | **E** |
| INV-04 | A valid Quotation is required before confirmation; an expired Quotation cannot confirm a Booking | **E** |
| INV-05 | Acceptance of an already expired Quotation is rejected | **D** |
| INV-06 | Voyage capacity must be reserved before confirmation | **E** |
| INV-07 | Successful reservations must never exceed available capacity, including under concurrency | **E** |
| INV-08 | Confirmation requires the applicable immediate-payment, deferred-payment, or credit conditions to be satisfied | **E** |
| INV-09 | Repeated technical processing of the same payment obligation must not charge twice | **E** |
| INV-10 | Duplicate delivery of the same payment callback must not confirm the Booking more than once | **E** |
| INV-11 | A Shipment can only be created for a confirmed Booking | **E** |
| INV-12 | Available capacity must not become negative | **D** |
| INV-13 | A Cancelled Booking cannot be modified or confirmed | **P** — provisional / suggested |
 
### 1.2 Policy catalogue (happy path)
 
All policies use `When [Event], then [Command]`. Anything that does not fit that shape is **not** listed here. Two things are deliberately excluded: the **creation-validation sequence** (§1.2a), which is command handling rather than reaction; and the **deferred-payment branch** (§1.2b), which has no command to name and so cannot form a Policy. Every policy below is **derived orchestration** (**D**) unless marked otherwise — the challenge states the *sequence*, and the analysis (§5) explicitly records that this sequence "must not be interpreted as a single Aggregate boundary or a single transaction boundary."
 
| ID | Policy | Classification | Note |
| --- | --- | --- | --- |
| POL-02 | When `QuotationRequested`, then `CalculateQuotation` | **D** | |
| POL-03 | When `QuotationCalculated`, then present the priced offer to the Customer | **D** | Terminates in a human decision, not an automated command. Included because the wall must show why `AcceptQuotation` becomes possible. |
| POL-04 | When `QuotationAccepted`, then `ReserveCapacity` | **D** | |
| POL-05 | When `CapacityReserved` **and** the Agreement requires **immediate payment**, then `InitiatePayment` | **D** | The existence of the immediate-payment arrangement is grounded in BR-08 (**E**); the exact criteria that select this branch are unresolved — see H-09a. |
| POL-06 | When `CapacityReserved` **and** the Agreement permits **credit-based confirmation**, then `ValidateCredit` | **D** | Credit-based confirmation only. Deferred payment is **not** routed here and has **no** Policy — see §1.2b. |
| POL-07 | When `PaymentSucceeded`, then `ConfirmBooking` | **D** | Must be idempotent per INV-10 (**E**). |
| POL-08 | When `CreditApproved`, then `ConfirmBooking` | **D** | |
| POL-09 | When `BookingConfirmed`, then `CreateShipment` | **D** | Cardinality unresolved — "exactly one Shipment per Booking" was **rejected** by the analysis. See H-16. |
 
### 1.2b Unresolved branch — deferred payment
 
BR-08 (**E**) names three distinct payment arrangements. Two of them produce a Policy; the third does not, because a Policy is strictly `When [Event], then [Command]` and there is no grounded command to name. A policy whose consequence is "no command is asserted" is not a Policy, so **deferred payment is recorded here as an unresolved branch rather than in the policy catalogue**:
 
```
CapacityReserved
  → Deferred-payment arrangement          (UNRESOLVED BRANCH)
      → H-09b: What exact condition satisfies deferred-payment requirements?
```
 
Nothing further is asserted for this branch: **no command, no domain event, no decision owner, no candidate context, and no Policy**, until the business rule is clarified. No placeholder command is invented.
 
The other two branches are unaffected:
 
| Arrangement | Policy | Command | Event |
| --- | --- | --- | --- |
| Immediate payment | POL-05 | `InitiatePayment` | `PaymentSucceeded` |
| Credit-based confirmation | POL-06 | `ValidateCredit` | `CreditApproved` |
| **Deferred payment** | **none — unresolved branch** | **none** | **none** |
 
**Deferred payment remains distinct from credit-based confirmation.** What selects between the three arrangements is **H-09a**; what satisfies the deferred branch is **H-09b**.
 
### 1.2a Creation-validation sequence — **not** an Event Storming Policy
 
A Policy in this document is strictly `When [Event], then [Command]`. The Create Booking step does not fit that shape and therefore has **no** policy sticky:
 
- `CreateBooking` → `ValidateAgreement` would be **Command → Command**.
- `AgreementValidated` → `BookingCreated` would be **Event → Event**.
Both are **command handling**, not reaction. They are recorded here as a single **creation precondition sequence**, identified as **CVS-01**, and are deliberately excluded from the policy catalogue in §1.2.
 
**CVS-01 — Create Booking command-handling / creation-validation sequence** *(classification: **D**, derived from analysis §5)*
 
```
Customer
  → CreateBooking                       (command — customer intent)
      → ValidateAgreement               (creation precondition, inside command handling)
          → AgreementValidationFailed   → creation rejected; NO BookingCreated is emitted;
                                          no Booking comes into existence
          or
          → AgreementValidated          → BookingCreated                (domain event)
```
 
What CVS-01 is and is not:
 
- It **is** a precondition check performed while handling one command, before any Booking becomes a business fact.
- It is **not** a Policy, and must not be drawn as one on the wall or listed as one in §1.2.
- It is **not** a transaction boundary, an Aggregate boundary, or a statement about persistence mechanics. Those remain out of scope at Big Picture level.
- It does **not** change the sequencing decision recorded in the previous revision — only its classification. `ValidateAgreement` still precedes `BookingCreated`, and a failed validation still yields no Booking.
### 1.3 Facilitation notes on the happy path
 
- **`CreateBooking` is intent; `BookingCreated` is the outcome of successful creation validation.** The modelled sequence is **CVS-01** (§1.2a):
  `Customer` → `CreateBooking` → `ValidateAgreement` → **either** `AgreementValidationFailed` (creation rejected — no Booking is created, and `BookingCreated` is never emitted) **or** `AgreementValidated` → `BookingCreated`.
  This is a **creation precondition / command-handling sequence, not an Event Storming Policy** — it is Command → Command and Event → Event, neither of which fits `When [Event], then [Command]`. The challenge's happy-path wording "Create Booking → Validate Agreement" is read as **business-process wording** describing the order in which the business thinks about the steps. It is not read as a statement about event ordering or about when a Booking becomes a persisted fact. The corrected reading is required because the challenge also expects Booking creation to *fail* on an inactive Agreement (challenge §11 suggested invariants, §13 suggested tests), which is only expressible if validation precedes the creation fact.
- **What remains open at step 1–2 is the eligibility criteria, not the ordering.** H-03 is narrowed accordingly: the ordering is now decided as above, while *which* validations are creation-blocking versus later-blocking remains unresolved.
- **Step 3 is repeatable and optional at Draft time.** Per **A-01**, a Draft Booking may temporarily exist with no Container Requests; the gate (INV-03, **E**) bites at step 4, not at step 1.
- **Step 5 is the first point where the Booking is priceable**, and per **A-02** it is the first point where a Quotation reference can exist at all.
- **Step 8 is a three-way branch, not a two-way one.** BR-08 (**E**) names three distinct arrangements — immediate payment, deferred payment, and credit-based confirmation. **Deferred payment is not a form of credit.** Only two of the three have a grounded command: `InitiatePayment` for immediate payment and `ValidateCredit` for credit-based confirmation. Deferred payment has **no command, no event, no decision owner, and no Policy** in this model; it is recorded in §1.2b as an unresolved branch terminating in open question **H-09b**. What selects between the three branches is **H-09a**.
- **Step 10 does not close the Booking.** No event in this model transitions a Booking to `Completed`; that trigger is undefined (H-14) and is not invented here.
- **All decision owners and contexts on this wall are candidates.** Nothing in §1 or §2 fixes an Aggregate boundary, a Bounded Context boundary, or a transaction boundary. Those decisions belong to the next phase.
---
 
## 2. Failure Flow Event Storming Table
 
All eight explicitly required failure scenarios, plus the derived compensation they imply.
 
| F# | Scenario *(as stated in the challenge)* | Actor | Command | Decision owner / Candidate Aggregate | Domain Event | Policy | External System | Business Rule / Invariant | Candidate Bounded Context | Hotspot | Relevant accepted assumption |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| F-1 | The Agreement is inactive or expired | System *(Create Booking process)* | `ValidateAgreement` | Candidate Aggregate **Agreement** — refuses eligibility | `AgreementValidationFailed` — **and `BookingCreated` is never emitted, so no Booking comes into existence** | *(no Policy at creation time — this is the failure branch of CVS-01, §1.2a)*; POL-F1 applies only to the later-refusal case | — | INV-02 **E**; A-04 **A** (route / Container-type restrictions may also cause refusal); A-05 **A** (the same refusal may occur later, at confirmation, against an already existing Booking) | Candidate Context: Commercial Agreement | H-01, H-02, H-03 | A-03, A-04, A-05 |
| F-2 | The Quotation expires before acceptance | Time *(the passage of time is the trigger — no actor and no command)*, then Customer | *(no command produces expiry)*; then `AcceptQuotation` | Candidate Aggregate **Quotation** — carries its own expiration date and refuses acceptance that arrives after it | `QuotationExpired` *(business fact produced by time passing)*, then `QuotationAcceptanceRejected` | POL-F2 | — | INV-04 **E**; INV-05 **D**; A-06 **A** (a material change also invalidates a Quotation and requires repricing) | Candidate Context: Pricing & Quotation | H-05, H-18 | A-06 |
| F-3 | Voyage capacity is unavailable | System *(Booking process)* | `ReserveCapacity` | Candidate Aggregate **Voyage Capacity** — refuses the reservation | `CapacityReservationRejected` | POL-F3 | — | INV-06 **E**; INV-07 **E**; A-07 **A** — all-or-nothing, so a partial reservation is **not** a permitted outcome in the current scope | Candidate Context: Voyage & Capacity | H-06, H-07 | A-07 |
| F-4 | Two Bookings attempt to reserve the last available capacity | System *(two concurrent Booking processes)* | `ReserveCapacity` ×2 | Candidate Aggregate **Voyage Capacity** — a single candidate decision owner is what would make the outcome deterministic | `CapacityReserved` *(one)* + `CapacityReservationRejected` *(the other)* | POL-F3 applies to the losing attempt | — | INV-07 **E**; INV-12 **D** | Candidate Context: Voyage & Capacity | H-06 | A-07 |
| F-5 | Payment fails | External Payment Provider *(outcome)*, System *(reaction)* | `InitiatePayment` | Candidate Aggregate **Payment** — records the failed outcome | `PaymentFailed` | POL-F5 | **External Payment Provider** | INV-08 **E**; A-09 **A** — a failed immediate Payment does not satisfy confirmation requirements | Candidate Context: Payment & Settlement | H-08, H-10 | A-09 |
| F-6 | A payment callback is delivered more than once | External Payment Provider | `ProcessPaymentCallback` **D** | Candidate Aggregate **Payment** — owns recognition of a callback already seen | `DuplicatePaymentCallbackIgnored` — **derived processing outcome, not classified as a Domain Event** *(no second `PaymentSucceeded`, no second `BookingConfirmed`)* | POL-F6 | **External Payment Provider** | INV-09 **E**; INV-10 **E** | Candidate Contexts: Payment & Settlement → Booking | — | — |
| F-7 | Shipment creation fails after Booking confirmation | System *(Operations process)* | `CreateShipment` | Candidate Aggregate **Shipment** — fails to come into existence; candidate Aggregate **Booking** is *not* the decision owner here | `ShipmentCreationFailed` | POL-F7 | — | INV-11 **E**; **A-10 A** — the Booking **remains Confirmed**; the failure is an unresolved post-confirmation condition | Candidate Context: Shipment / Operational Execution | **H-11** | **A-10** |
| F-8 | A Booking is cancelled after capacity reservation | Customer *(or an authorised internal role — not defined by the challenge)* | `CancelBooking` **D**, then `ReleaseCapacity` **D** | Candidate Aggregate **Booking** decides cancellation; candidate Aggregate **Voyage Capacity** owns the release | `BookingCancelled`, then `CapacityReleased` | POL-F8 | *(possible provider involvement for refunds is **not** modelled — H-13)* | **BR-12 C** — challenge-required capability, not a standalone explicit business definition; **A-08 A** — cancellation releases reserved capacity *when not already operationally consumed*; INV-13 **P** — a Cancelled Booking cannot be modified or confirmed | Candidate Contexts: Booking → Voyage & Capacity | H-12, H-13, H-19 | A-08 |
 
### 2.1 Failure policy catalogue
 
| ID | Policy | Classification | Note |
| --- | --- | --- | --- |
| POL-F1 | When `AgreementValidationFailed` occurs **against an existing Booking** (the later revalidation case, per **A-05**), then halt that Booking's progression toward confirmation | **D** | **The creation-time failure is not covered by this policy.** At creation time there is no Booking and no event to react to, so the refusal belongs to **CVS-01** (§1.2a) as a command-handling outcome, not to a policy. For the later case, the resulting Booking state is **not** decided here — whether it stays in its current state, is rejected, or is cancelled is unspecified → H-12. |
| POL-F2 | When `QuotationExpired`, then reject any subsequent `AcceptQuotation` | **D** | Equivalently expressible without the expiry fact at all: the candidate Quotation decision owner checks its expiration date when `AcceptQuotation` arrives. Both readings are on the wall and neither introduces an expiry command. Whether a **new** `RequestQuotation` is automatically triggered is **not** decided — no business rule supports auto-requoting. |
| POL-F3 | When `CapacityReservationRejected`, then halt progression toward payment and confirmation | **D** | Whether the Booking waits, is offered an alternative Voyage, or is cancelled is unspecified → H-12. |
| POL-F5 | When `PaymentFailed`, then do **not** issue `ConfirmBooking` | **D**, grounded in INV-08 **E** and A-09 **A** | Deliberately incomplete. The effect on the *already reserved capacity* is an explicit open question (**H-08**), and whether a **Business Payment Retry** is permitted is deferred (**H-10**). No release and no retry policy is asserted here. |
| POL-F6 | When a payment callback is received that has already been processed, then `DuplicatePaymentCallbackIgnored` and issue no further command | **D**, grounded in INV-09/INV-10 **E** | This is a *business* idempotency statement: the same payment obligation yields at most one charge and at most one confirmation. `DuplicatePaymentCallbackIgnored` is a **derived processing outcome**, not a Domain Event. **This does not imply that it will become a persisted or published Domain or Integration Event.** The mechanism is an architecture concern and is not decided on this wall. |
| POL-F7 | When `ShipmentCreationFailed`, then raise the condition for resolution — **and do not reverse `BookingConfirmed`** | **A** (A-10) | The absence of an automatic compensating command is deliberate. Per A-10, recovery is an architectural decision and **must not be invented as a business rule** → H-11. |
| POL-F8 | When `BookingCancelled`, then `ReleaseCapacity` | **A** (A-08) | Conditional on the capacity not already being operationally consumed. Financial consequences (refund, cancellation fee) are **deferred** → H-13. |
 
### 2.2 Two distinctions the wall must keep visible
 
**Technical Payment Retry vs Business Payment Retry** (glossary, `requirements-analysis.md` §10) — these are different concepts and are modelled differently:
 
| | Technical Payment Retry | Business Payment Retry |
| --- | --- | --- |
| What it is | Re-execution of the *same* payment operation after a technical failure | A *new* payment attempt after a failed business outcome |
| Status | **E** — the challenge explicitly requires that it not charge twice (INV-09) | **Q / Deferred** — the challenge does not state whether it is allowed |
| On the wall | Same payment obligation, at most one `PaymentSucceeded`; a repeat callback yields the derived processing outcome `DuplicatePaymentCallbackIgnored` | **No policy is drawn.** A new `InitiatePayment` after `PaymentFailed` is a hotspot (**H-10**), not a modelled flow |
 
**Cancelled Booking immutability (INV-13) is provisional, not confirmed.** It appears on the wall as a provisional rule sticky attached to the Booking decision owner. It constrains `ConfirmBooking` and `AddContainerRequest` *if adopted*. It is drawn in the diagram as a hotspot-linked rule rather than as a hard invariant.
 
---
 
## 3. Candidate Bounded Context Observations
 
These are **candidate language boundaries observed on the wall**. They are not modules, not services, not databases, and imply no deployment or data-ownership decision. Nothing below should be read as a chosen architecture.
 
| Candidate Context | Language it owns | Decision owners inside it | Why the wall suggests a boundary | Unresolved |
| --- | --- | --- | --- | --- |
| **Customer** | Customer identity and existence | Candidate Aggregate Customer | INV-01 (**E**) requires the Customer to exist *before* a Booking; the candidate Booking decision owner never decides Customer validity | Whether Customer and Agreement are one language or two — the challenge lists them as separate business areas but the analysis ties them together via **A-03** |
| **Commercial Agreement** | Agreement eligibility, validity period, payment terms, credit limit, discount rules, allowed routes, allowed Container types | Candidate Aggregate Agreement | Every eligibility refusal (F-1) is decided here, never in Booking. The analysis explicitly collapses "active" and "valid" into a single *Agreement eligibility* concept | H-01 (criteria), H-02 (Customer ownership), and critically **H-17** — whether credit decisions belong here or in Payment. Note BR-08 (**E**) names deferred payment as a *third* arrangement distinct from credit (**H-09b**) |
| **Pricing & Quotation** | Price, currency, price breakdown, expiration, offer validity | Candidate Aggregate Quotation | The candidate Quotation decision owner carries its own expiration (F-2) and refuses late acceptance without asking Booking. Pricing depends on business information originating from multiple candidate contexts (BR-04, **E**). The relationship and integration style will be decided later during Context Mapping | H-05 (does acceptance survive expiry?), H-18 (validity criteria beyond expiration) |
| **Booking** | The Booking lifecycle, Container Requests as expressed Customer demand, the commercial commitment | Candidate Aggregate Booking | Booking appears as the *process owner* of the whole flow but the *decision owner* of very little: it does not decide eligibility, price, capacity, or settlement. This is the strongest signal on the wall that the flow is a coordination of candidate contexts rather than one model. It remains an observation, not a boundary decision | H-03 (which validations are creation-blocking), H-12 (which states permit cancellation), H-14 (what completes a Booking), H-19 (immutability, provisional) |
| **Voyage & Capacity** | Voyage schedule, total and available capacity, reservations and releases | Candidate Aggregate Voyage Capacity | INV-07 (**E**) — the no-overbooking invariant under concurrency — suggests that reservations need a single decision owner. F-4 exists purely to force this boundary into the open | H-06 (how Container type/size/quantity/weight consume capacity), H-07 (does a reservation expire — **explicitly an open question, not an accepted rule**) |
| **Payment & Settlement** | Payment obligation, settlement lifecycle, callbacks, duplicate suppression | Candidate Aggregate Payment | The only candidate context with a genuine **External System** relationship. INV-09/INV-10 (**E**) are stated in payment language, not booking language | H-08 (effect of failure on capacity), H-09a (branch selection), H-09b (what deferred payment requires), H-17 (where credit lives), H-10 (business retry) |
| **Shipment / Operational Execution** | Operational execution of a confirmed Booking | Candidate Aggregate Shipment | INV-11 (**E**) makes Shipment strictly downstream of confirmation. **A-10** states that Shipment creation failure does not automatically reverse Booking confirmation. Whether the failure is communicated back to Booking or to a coordinating process remains an architectural decision | H-11 (what happens to the confirmed Booking), H-16 (cardinality — "exactly one Shipment per Booking" was **rejected**) |
| **Equipment / Physical Container** *(candidate only)* | Physical Container as an operational asset | *(not yet identified)* | **A-11** separates Container Request (demand, inside Booking) from Physical Container (asset, allocated after confirmation). BR-11 (**E**) makes allocation a *capability*, not a mandatory outcome, so this context may not exist yet | H-15 — whether these are two lifecycles or one. The analysis explicitly leaves this to the candidate |
 
### 3.1 Cross-context language observations
 
- **Container Type appears across several candidate contexts** — Agreement (allowed types, **A-04**), Booking (Container Requests, BR-06 **E**), Pricing (a calculation input, BR-04 **E**), and Voyage Capacity (consumption, H-06). The terminology is shared, but whether it should use the same model, representation, and semantics across contexts has not yet been decided.
- **Origin / Destination / Route** similarly spans Agreement (allowed routes), Booking, Pricing, and Voyage. The same caution applies: shared terminology does not yet imply a shared model.
- **Money and Currency** appear in Pricing, Payment, and Agreement (credit limit). Whether these are the same concept is not addressed by the challenge.
- **The candidate Booking context has the widest reach and the least decision authority.** Every step it "owns" in the required sequence is actually adjudicated elsewhere. This is the single most important observation for the later Bounded Context and Aggregate design deliverable, and it is a *finding*, not yet a decision.
- **Only one External System is grounded in the sources**: the payment provider. No other external party is introduced, and none should be invented — in particular, no external pricing, tariff, rate, or FX system is proposed at this stage.
- **No Context Map relationships are asserted here.** Integration styles and relationship patterns between candidate contexts are deliberately out of scope for Big Picture Event Storming and will be decided later during Context Mapping.
---
 
## 4. Hotspots and Unresolved Questions
 
Every hotspot below traces to `requirements-analysis.md` §7 (critical ambiguities) or §8 (prioritized open business questions). **None is resolved here.** Priority markers are carried from §8.
 
| ID | Hotspot | Where it burns on the wall | Priority | Status carried from the analysis |
| --- | --- | --- | --- | --- |
| **H-01** | What exact conditions make an Agreement *active and valid* for a Booking? | Steps 1, 2, 9; F-1 | 1 | Open question. "Active" and "valid" are combined into **Agreement eligibility** while preserving the terminology ambiguity |
| **H-02** | Must the Agreement belong to the same Customer as the Booking? | Steps 1, 2; F-1 | 1 | Open question, currently covered by accepted assumption **A-03** — assumption, not requirement |
| **H-03** | Which validations are *creation-blocking* versus enforced later in the lifecycle? | Steps 1–2; CVS-01 (§1.2a); F-1 | 1 | **Narrowed.** The ordering is now decided: `CreateBooking` → `ValidateAgreement` → `BookingCreated` only on success, following analysis §5, which expects Booking creation to fail on an inactive Agreement. The challenge's "Create Booking → Validate Agreement" wording is read as business-process wording, not event ordering. What remains open is *which* checks block creation and which are re-applied later (**A-05**) |
| **H-04** | Which Booking changes invalidate an existing Quotation? | Steps 3, 5 | 2 | Open question; **A-06** covers pricing-input changes only |
| **H-05** | Does an accepted Quotation remain commercially binding past its original expiration? | Steps 6, 9; F-2 | 1 | Open question. "Acceptance always overrides expiration" was **rejected** pending business confirmation |
| **H-06** | How do Container type, size, quantity, and weight consume Voyage capacity? | Step 7; F-3, F-4 | 1 | Open question; exact capacity-unit / TEU-style model **deferred** |
| **H-07** | Does a capacity reservation expire automatically, and after how long? | Step 7; F-3 | 1 | **Open question — explicitly removed from accepted assumptions.** No expiration policy is drawn on this wall |
| **H-08** | What happens to reserved capacity when payment fails? | F-5; POL-F5 | 1 | Open question. No `ReleaseCapacity` is triggered by `PaymentFailed` in this model |
| **H-09a** | What selects between the three payment arrangements, and where does that decision live? | Steps 8a/8b/8c, 9; POL-05, POL-06, §1.2b | 1 | Open question. BR-08 (**E**) names immediate payment, deferred payment, and credit-based confirmation as three distinct arrangements; the selection criteria are unstated. This also determines whether the branch selector belongs to Agreement or Payment |
| **H-09b** | What exact condition satisfies **deferred-payment** requirements? | Step 8c; §1.2b unresolved branch | 1 | Open question. **Deferred payment is not credit.** The branch terminates in this hotspot: no command, event, decision owner, candidate context, or Policy is asserted, and no placeholder command is invented |
| **H-10** | Is a **Business Payment Retry** permitted after `PaymentFailed`? | F-5 | 1 | **Deferred / open.** Distinct from Technical Payment Retry (INV-09, **E**) |
| **H-11** | What happens to the confirmed Booking when Shipment creation fails? | F-7; POL-F7 | 1 | Open question. **A-10** holds the Booking Confirmed; recovery is an architectural decision and **must not be invented as a business rule** |
| **H-12** | Which Booking states permit cancellation, and what happens to capacity, payment, and credit? | F-8; POL-F1, POL-F3 | 1 | Open question. Only the capacity half is covered, by **A-08** |
| **H-13** | Refund and cancellation-fee policy | F-8 | — | **Deferred** |
| **H-14** | What event moves a Booking to `Completed`? | *(absent from the wall)* | 2 | Open question. Whether Shipment completion completes the Booking is **deferred** |
| **H-15** | Are Container Requests and allocated Physical Containers distinct concepts with separate lifecycles? | Steps 3, 10 | 2 | Open question; **A-11** treats them as distinct — assumption, not requirement |
| **H-16** | How many Shipments may a confirmed Booking have? | Step 10; POL-09 | — | "Exactly one Shipment per Booking" was **rejected** because cardinality is unspecified |
| **H-17** | Are credit reservation, consumption, restoration, and concurrency rules needed — and where do they live? | Step 8b | 1 | Open question (credit-based confirmation is undefined). Distinct from H-09b, which concerns deferred payment |
| **H-18** | What makes a Quotation *valid* beyond not being expired? | Steps 5, 6; F-2 | — | Critical ambiguity; expiration is defined, other criteria are not |
| **H-19** | Is a Cancelled Booking genuinely immutable? | Step 9; F-8 | — | **Provisional / suggested invariant** (INV-13), not a confirmed business rule |
 
### 4.1 What is deliberately absent from this model
 
Naming the gaps is part of the facilitation output:
 
- **No Booking `Completed` transition** — nothing in the sources defines the trigger (H-14).
- **No automatic capacity release on payment failure** — H-08 is open; drawing the policy would invent a rule.
- **No capacity reservation expiry timer** — H-07 is explicitly an open question, not an accepted rule.
- **No compensating command reversing `BookingConfirmed` after `ShipmentCreationFailed`** — forbidden by **A-10**.
- **No automatic re-quotation after `QuotationExpired`** — unsupported by any rule.
- **No business payment retry loop** — H-10 is deferred.
- **No refund flow on cancellation** — H-13 is deferred.
- **No second External System** beyond the payment provider — and specifically no external pricing, tariff, rate, or FX system.
- **No `ExpireQuotation` command** — the challenge defines an expiration date and an expiry failure scenario, but never an expiry command. Expiry is time passing, or a validity check at acceptance.
- **No command, event, decision owner, or Policy for deferred payment** — the branch is unresolved (§1.2b) and terminates in H-09b; no placeholder is asserted.
- **No Context Map relationships** — no Conformist, Customer/Supplier, Anti-Corruption Layer, or Shared Kernel is proposed at this stage.
- **No shared model for terms that span contexts** — shared terminology (Container Type, Route, Money) is observed, not resolved.
- **No final Aggregate or Bounded Context boundaries** — everything in §1–§3 is a candidate for the next Domain Design phase.
---
 
## 5. Mermaid Source — Big Picture Event Storming Diagram
 
### 5.1 Main diagram — happy path with failure branches
 
Sticky colours follow Event Storming convention: orange = Domain Event, blue = Command, yellow = Actor, large yellow = candidate Aggregate / decision owner, lilac = Policy, pink = External System, red = Hotspot, green = Business Rule. Two non-standard stickies are used and labelled as such: dashed teal = creation precondition step (**CVS-01**, not a Policy), dashed grey = derived processing outcome (not a Domain Event), dotted red outline on white = unresolved branch (nothing asserted).
 
```mermaid
%%{init: {'flowchart': {'curve': 'basis'}, 'themeVariables': {'fontSize': '13px'}}}%%
flowchart TD
 
  classDef actor      fill:#FFE97F,stroke:#B8A02A,stroke-width:1px,color:#222
  classDef command    fill:#7FB2F0,stroke:#2E6BB8,stroke-width:1px,color:#111
  classDef aggregate  fill:#FFF4B0,stroke:#C2A93A,stroke-width:2px,color:#111
  classDef event      fill:#FFA94D,stroke:#C9600A,stroke-width:1px,color:#111
  classDef failevent  fill:#FFB9A0,stroke:#B33A1A,stroke-width:1px,color:#111
  classDef policy     fill:#D6BCFA,stroke:#7C4DBE,stroke-width:1px,color:#111
  classDef external   fill:#F8A5C2,stroke:#B03060,stroke-width:1px,color:#111
  classDef hotspot    fill:#FF6B6B,stroke:#8B0000,stroke-width:2px,color:#fff
  classDef rule       fill:#B7E4C7,stroke:#2D6A4F,stroke-width:1px,color:#111
  classDef outcome    fill:#E2E8F0,stroke:#64748B,stroke-width:1px,stroke-dasharray:4 3,color:#111
  classDef precond    fill:#CFE8E4,stroke:#2A7F76,stroke-width:2px,stroke-dasharray:6 3,color:#111
  classDef unresolved fill:#FFFFFF,stroke:#8B0000,stroke-width:2px,stroke-dasharray:2 4,color:#111
 
  A_CUST["Customer"]:::actor
  A_TIME["Time passes"]:::actor
  X_PAY["External Payment Provider"]:::external
 
  subgraph BC_BOOK["Candidate Context: Booking"]
    C1["CreateBooking<br/>customer intent"]:::command
    AG_BK["Candidate Aggregate Booking<br/>candidate decision owner"]:::aggregate
    CVS1B["CVS-01 step 3<br/>on AgreementValidated,<br/>emit BookingCreated<br/>Event to Event NOT a Policy"]:::precond
    E1["BookingCreated<br/>emitted only after<br/>creation validation succeeds"]:::event
    NB["No Booking is created<br/>BookingCreated is never emitted"]:::failevent
    R1["INV-01 Customer must exist E<br/>A-01 Draft may have no Container Requests<br/>A-02 Draft may have no Quotation reference"]:::rule
    C3["AddContainerRequest"]:::command
    E3["ContainerRequestAdded"]:::event
    C4["RequestQuotation"]:::command
    E4["QuotationRequested"]:::event
    R3["INV-03 At least one Container Request<br/>before quotation E"]:::rule
    P4["POL-04 When QuotationAccepted,<br/>then ReserveCapacity"]:::policy
    C9["ConfirmBooking"]:::command
    E9["BookingConfirmed"]:::event
    R9["INV-04, INV-06, INV-08 E<br/>INV-10 no duplicate confirmation E<br/>A-05 Agreement revalidated at confirmation<br/>INV-13 Cancelled Booking immutable P"]:::rule
    C_CANCEL["CancelBooking D"]:::command
    E_CANCEL["BookingCancelled"]:::failevent
    R12["BR-12 C challenge-required capability<br/>not a standalone explicit requirement<br/>A-08 release capacity if not yet consumed<br/>INV-13 Cancelled Booking immutable P"]:::rule
    P_F8["POL-F8 When BookingCancelled,<br/>then ReleaseCapacity A-08"]:::policy
  end
 
  subgraph BC_AGR["Candidate Context: Commercial Agreement"]
    CVS1["CVS-01 creation precondition<br/>while handling CreateBooking,<br/>run ValidateAgreement first<br/>Command to Command NOT a Policy"]:::precond
    C2["ValidateAgreement"]:::command
    AG_AG["Candidate Aggregate Agreement<br/>candidate owner of Agreement eligibility"]:::aggregate
    E2["AgreementValidated"]:::event
    EF1["AgreementValidationFailed"]:::failevent
    R2["INV-02 Eligible Agreement E<br/>A-03 Agreement belongs to same Customer<br/>A-04 Allowed routes and Container types"]:::rule
    C8B["ValidateCredit"]:::command
    E8B["CreditApproved"]:::event
    P6["POL-06 When CapacityReserved and<br/>CREDIT-BASED confirmation applies,<br/>then ValidateCredit"]:::policy
  end
 
  subgraph BC_PRC["Candidate Context: Pricing and Quotation"]
    P2["POL-02 When QuotationRequested,<br/>then CalculateQuotation"]:::policy
    C5["CalculateQuotation"]:::command
    AG_QT["Candidate Aggregate Quotation<br/>carries price and expiration"]:::aggregate
    E5["QuotationCalculated"]:::event
    P3["POL-03 When QuotationCalculated,<br/>then present offer to Customer"]:::policy
    C6["AcceptQuotation"]:::command
    E6["QuotationAccepted"]:::event
    E_EXP["QuotationExpired<br/>business fact from time passing<br/>NO ExpireQuotation command exists"]:::failevent
    EF2["QuotationAcceptanceRejected"]:::failevent
    R6["BR-04 price, currency, breakdown, expiry E<br/>INV-04 valid Quotation before confirmation E<br/>INV-05 expired Quotation cannot be accepted D<br/>A-06 material change invalidates Quotation"]:::rule
  end
 
  subgraph BC_CAP["Candidate Context: Voyage and Capacity"]
    C7["ReserveCapacity"]:::command
    AG_VC["Candidate Aggregate Voyage Capacity<br/>candidate owner of no-overbooking"]:::aggregate
    E7["CapacityReserved"]:::event
    EF3["CapacityReservationRejected"]:::failevent
    C_REL["ReleaseCapacity D"]:::command
    E_REL["CapacityReleased"]:::failevent
    R7["INV-06 reserve before confirmation E<br/>INV-07 no overbooking under concurrency E<br/>INV-12 capacity not negative D<br/>A-07 all-or-nothing reservation"]:::rule
  end
 
  subgraph BC_PAY["Candidate Context: Payment and Settlement"]
    P5["POL-05 When CapacityReserved and<br/>immediate payment required,<br/>then InitiatePayment"]:::policy
    C8A["InitiatePayment"]:::command
    AG_PY["Candidate Aggregate Payment<br/>candidate owner of settlement"]:::aggregate
    E8A["PaymentSucceeded"]:::event
    EF5["PaymentFailed"]:::failevent
    C_CB["ProcessPaymentCallback D"]:::command
    EF6["DuplicatePaymentCallbackIgnored<br/>DERIVED PROCESSING OUTCOME<br/>not a Domain Event"]:::outcome
    P7["POL-07 When PaymentSucceeded,<br/>then ConfirmBooking"]:::policy
    P8["POL-08 When CreditApproved,<br/>then ConfirmBooking"]:::policy
    UB1["UNRESOLVED BRANCH<br/>Deferred-payment arrangement<br/>no command, no event, no owner<br/>NOT a Policy"]:::unresolved
    R8["BR-08 three distinct arrangements E<br/>immediate payment, deferred payment, credit<br/>deferred payment is NOT credit<br/>INV-08 payment satisfied before confirmation E<br/>INV-09 technical retry must not charge twice E<br/>A-09 failed payment does not satisfy confirmation"]:::rule
  end
 
  subgraph BC_SHP["Candidate Context: Shipment and Operational Execution"]
    P9["POL-09 When BookingConfirmed,<br/>then CreateShipment"]:::policy
    C10["CreateShipment"]:::command
    AG_SH["Candidate Aggregate Shipment<br/>candidate owner of execution"]:::aggregate
    E10["ShipmentCreated"]:::event
    EF7["ShipmentCreationFailed"]:::failevent
    R10["INV-11 only for a confirmed Booking E<br/>BR-11 physical allocation is a capability E<br/>A-10 Booking remains Confirmed on failure"]:::rule
  end
 
  subgraph HS["Hotspots and Open Questions"]
    H01["H-01 What makes an Agreement eligible"]:::hotspot
    H03["H-03 Which validations are creation-blocking<br/>versus enforced later in the lifecycle"]:::hotspot
    H05["H-05 Does acceptance survive expiration"]:::hotspot
    H06["H-06 How is capacity consumed"]:::hotspot
    H07["H-07 Does a capacity reservation expire<br/>OPEN QUESTION not an accepted rule"]:::hotspot
    H08["H-08 What happens to reserved capacity<br/>when payment fails"]:::hotspot
    H09A["H-09a What selects between the three<br/>payment arrangements and where"]:::hotspot
    H09B["H-09b What exact condition satisfies<br/>DEFERRED PAYMENT requirements"]:::hotspot
    H10["H-10 Is a Business Payment Retry allowed<br/>distinct from Technical Retry"]:::hotspot
    H11["H-11 What happens to the confirmed Booking<br/>when Shipment creation fails"]:::hotspot
    H12["H-12 Which states permit cancellation"]:::hotspot
    H16["H-16 How many Shipments per Booking"]:::hotspot
    H19["H-19 Cancelled Booking immutability<br/>PROVISIONAL"]:::hotspot
  end
 
  A_CUST --> C1 --> CVS1 --> C2 --> AG_AG --> E2
  AG_BK -.- R1
  AG_AG -.- R2
  AG_AG --> EF1
  EF1 --> NB
  NB -.- CVS1
  E2 --> CVS1B --> AG_BK --> E1
  E1 --> C3
  A_CUST --> C3 --> AG_BK
  AG_BK --> E3
  E3 --> C4
  A_CUST --> C4 --> AG_BK
  AG_BK --> E4
  AG_BK -.- R3
  E4 --> P2 --> C5 --> AG_QT --> E5
  AG_QT -.- R6
  E5 --> P3 --> C6
  A_CUST --> C6 --> AG_QT
  AG_QT --> E6
  A_TIME --> E_EXP
  E_EXP -.->|POL-F2| AG_QT
  AG_QT --> EF2
  E6 --> P4 --> C7 --> AG_VC --> E7
  AG_VC -.- R7
  AG_VC --> EF3
  E7 --> P5 --> C8A --> AG_PY
  E7 --> P6 --> C8B --> AG_AG
  E7 -.->|deferred-payment arrangement| UB1
  UB1 --> H09B
  AG_AG --> E8B
  C8A --> X_PAY
  X_PAY --> C_CB --> AG_PY
  AG_PY --> E8A
  AG_PY --> EF5
  AG_PY --> EF6
  AG_PY -.- R8
  E8A --> P7 --> C9
  E8B --> P8 --> C9
  C9 --> AG_BK
  AG_BK --> E9
  AG_BK -.- R9
  E9 --> P9 --> C10 --> AG_SH --> E10
  AG_SH -.- R10
  AG_SH --> EF7
  A_CUST --> C_CANCEL --> AG_BK
  AG_BK --> E_CANCEL
  E_CANCEL --> P_F8 --> C_REL --> AG_VC
  AG_VC --> E_REL
 
  AG_AG -.- H01
  C1 -.- H03
  E6 -.- H05
  AG_VC -.- H06
  E7 -.- H07
  EF5 -.- H08
  EF5 -.- H10
  P5 -.- H09A
  P6 -.- H09A
  EF7 -.- H11
  E_CANCEL -.- R12
  E_CANCEL -.- H12
  E10 -.- H16
  E_CANCEL -.- H19
```
 
### 5.2 Companion diagram — the eight required failure scenarios
 
Provided separately because the eight scenarios are graded explicitly and are hard to read when overlaid on the happy path.
 
```mermaid
%%{init: {'flowchart': {'curve': 'linear'}, 'themeVariables': {'fontSize': '13px'}}}%%
flowchart LR
 
  classDef command   fill:#7FB2F0,stroke:#2E6BB8,color:#111
  classDef aggregate fill:#FFF4B0,stroke:#C2A93A,stroke-width:2px,color:#111
  classDef failevent fill:#FFB9A0,stroke:#B33A1A,color:#111
  classDef okevent   fill:#FFA94D,stroke:#C9600A,color:#111
  classDef policy    fill:#D6BCFA,stroke:#7C4DBE,color:#111
  classDef hotspot   fill:#FF6B6B,stroke:#8B0000,stroke-width:2px,color:#fff
  classDef external  fill:#F8A5C2,stroke:#B03060,color:#111
  classDef outcome   fill:#E2E8F0,stroke:#64748B,stroke-dasharray:4 3,color:#111
  classDef precond   fill:#CFE8E4,stroke:#2A7F76,stroke-width:2px,stroke-dasharray:6 3,color:#111
 
  subgraph S1["F-1 Agreement inactive or expired"]
    F1CMD["CreateBooking customer intent"]:::command --> F1CVS["CVS-01 creation precondition<br/>NOT an Event Storming Policy"]:::precond
    F1CVS --> F1C["ValidateAgreement"]:::command --> F1A["Candidate Aggregate Agreement"]:::aggregate --> F1E["AgreementValidationFailed"]:::failevent
    F1E --> F1NB["Creation rejected<br/>No Booking is created<br/>BookingCreated never emitted"]:::failevent
    F1NB --> F1H["POL-F1 covers only the LATER refusal<br/>against an existing Booking per A-05,<br/>where the resulting Booking state<br/>is UNSPECIFIED H-12"]:::hotspot
  end
 
  subgraph S2["F-2 Quotation expires before acceptance"]
    F2T["Time passes<br/>no actor no command"]:::external --> F2E["QuotationExpired<br/>NO ExpireQuotation command"]:::failevent
    F2E --> F2P["POL-F2 reject late acceptance"]:::policy --> F2A["Candidate Aggregate Quotation<br/>equivalently checks its expiration<br/>when AcceptQuotation arrives"]:::aggregate
    F2A --> F2E2["QuotationAcceptanceRejected"]:::failevent
    F2E2 --> F2H["H-05 does acceptance survive expiry<br/>No auto re-quotation is asserted"]:::hotspot
  end
 
  subgraph S3["F-3 Voyage capacity unavailable"]
    F3C["ReserveCapacity"]:::command --> F3A["Candidate Aggregate Voyage Capacity"]:::aggregate --> F3E["CapacityReservationRejected"]:::failevent
    F3E --> F3P["POL-F3 halt progression"]:::policy --> F3H["A-07 all-or-nothing<br/>partial reservation out of scope<br/>H-06 capacity unit undefined"]:::hotspot
  end
 
  subgraph S4["F-4 Two Bookings race for the last capacity"]
    F4C1["ReserveCapacity Booking A"]:::command --> F4A["Candidate Aggregate Voyage Capacity<br/>candidate single decision owner"]:::aggregate
    F4C2["ReserveCapacity Booking B"]:::command --> F4A
    F4A --> F4E1["CapacityReserved one winner"]:::okevent
    F4A --> F4E2["CapacityReservationRejected"]:::failevent
    F4A --> F4H["INV-07 E no overbooking<br/>Concurrency mechanism is an<br/>architecture concern not decided here"]:::hotspot
  end
 
  subgraph S5["F-5 Payment fails"]
    F5X["External Payment Provider"]:::external --> F5A["Candidate Aggregate Payment"]:::aggregate --> F5E["PaymentFailed"]:::failevent
    F5E --> F5P["POL-F5 do not ConfirmBooking<br/>INV-08 E A-09"]:::policy
    F5P --> F5H1["H-08 effect on reserved capacity<br/>OPEN no release asserted"]:::hotspot
    F5P --> F5H2["H-10 Business Payment Retry<br/>DEFERRED not modelled"]:::hotspot
  end
 
  subgraph S6["F-6 Duplicate payment callback"]
    F6X["External Payment Provider<br/>repeat delivery"]:::external --> F6C["ProcessPaymentCallback D"]:::command --> F6A["Candidate Aggregate Payment"]:::aggregate
    F6A --> F6E["DuplicatePaymentCallbackIgnored<br/>DERIVED PROCESSING OUTCOME<br/>not necessarily a published event"]:::outcome
    F6E --> F6P["POL-F6 issue no further command<br/>INV-09 and INV-10 E"]:::policy
    F6P --> F6R["At most one charge<br/>At most one BookingConfirmed"]:::okevent
  end
 
  subgraph S7["F-7 Shipment creation fails after confirmation"]
    F7C["CreateShipment"]:::command --> F7A["Candidate Aggregate Shipment"]:::aggregate --> F7E["ShipmentCreationFailed"]:::failevent
    F7E --> F7P["POL-F7 A-10<br/>Booking REMAINS Confirmed<br/>no automatic reversal"]:::policy
    F7P --> F7H["H-11 recovery is an architectural<br/>decision and must not be invented<br/>as a business rule"]:::hotspot
  end
 
  subgraph S8["F-8 Booking cancelled after capacity reservation"]
    F8C["CancelBooking D<br/>BR-12 C challenge-required capability"]:::command --> F8A["Candidate Aggregate Booking"]:::aggregate --> F8E["BookingCancelled"]:::failevent
    F8E --> F8P["POL-F8 A-08<br/>release capacity if not yet<br/>operationally consumed"]:::policy
    F8P --> F8C2["ReleaseCapacity D"]:::command --> F8A2["Candidate Aggregate Voyage Capacity"]:::aggregate --> F8E2["CapacityReleased"]:::failevent
    F8E --> F8H1["H-12 which states permit cancellation<br/>H-13 refund and fees DEFERRED"]:::hotspot
    F8E --> F8H2["H-19 Cancelled Booking immutability<br/>PROVISIONAL not confirmed"]:::hotspot
  end
```
 
---
 
## 6. Traceability Summary
 
| Requirement of this session | Where satisfied |
| --- | --- |
| Happy path: 10 required steps in order | §1, rows 1–10 |
| All eight explicit failure scenarios | §2, rows F-1 – F-8; §5.2 |
| Actor / Command / decision owner / Event / Policy / External System / Rule / Context / Hotspot / Assumption per step | §1 and §2 columns |
| Imperative command naming | §0.3 — 11 mandated names verbatim; 3 derived names flagged; no `ExpireQuotation`; no deferred-payment command |
| Past-tense event naming | §0.4 — 11 mandated names verbatim; 8 derived failure facts flagged; `DuplicatePaymentCallbackIgnored` classified separately as a derived processing outcome |
| Policies as `When [Event], then [Command]` | §1.2 and §2.1 |
| No microservices, modules, databases, classes, frameworks, deployment boundaries | Nothing of the kind proposed; §3 states the exclusion explicitly |
| Assumptions not converted into requirements | Every `A-xx` carries the **A** marker; §4.1 lists what was deliberately *not* drawn |
| Draft Booking may have no Container Requests | §1 row 1 (**A-01**); §1.3 |
| Draft Booking may have no Quotation reference | §1 row 1 (**A-02**) |
| Agreement assumed to belong to the same Customer | §1 rows 1–2 (**A-03**, marked assumption); H-02 kept open |
| Active + valid represented as *Agreement eligibility* | §1 row 2; §3 Commercial Agreement row; H-01 kept open |
| Capacity reservation expiration is an open question | **H-07**, marked as open question; §4.1 confirms no expiry policy is drawn |
| Technical vs Business Payment Retry distinguished | §2.2 comparison table; H-10 |
| Cancelled Booking immutability is provisional | INV-13 marked **P**; H-19; §5.2 subgraph S8 |
| Shipment failure does not reverse confirmation, recovery not invented | **A-10**; POL-F7; H-11; §4.1 |
| `BookingCreated` emitted only after successful creation validation | §1 rows 1–2; **CVS-01** (§1.2a); §1.3; §5.1; §5.2 subgraph S1 |
| Creation validation is a command-handling sequence, not a Policy | §1.2 exclusion note; **§1.2a**; §1.3; POL-F1 note; both diagrams use a distinct non-policy sticky |
| Policies remain strictly `When [Event], then [Command]` | §1.2 and §2.1 — no Command → Command or Event → Event entry remains |
| No `ExpireQuotation` command | §0.3; §2 row F-2; POL-F2; §4.1; §5.1; §5.2 subgraph S2 |
| Deferred payment separated from credit-based confirmation | §1 rows 8a/8b/8c; POL-05, POL-06; **§1.2b** unresolved branch; **H-09a**, **H-09b**; §5.1 |
| Deferred payment asserts no command, event, owner, or Policy | **§1.2b**; row 8c; H-09b; §4.1; §5.1 unresolved-branch sticky |
| Booking cancellation classified as challenge-required capability | Legend marker **C**; BR-12 in §1.1; §2 row F-8; §5.1 node R12; §5.2 subgraph S8 |
| No external pricing, tariff, rate, or FX system | H-20 removed; §3.1; §4.1 |
| No Context Map relationship patterns asserted | §3 Pricing row rewritten; §3.1 closing note; §4.1 |
| Shared terminology is not a shared model | §3.1 Container Type and Route notes |
| All Aggregates and Contexts remain candidates | §1, §2, §3 wording; §1.3 closing note; §4.1 |
 
---
 
## 7. Candidate Review Changes
 
Applied in this revision. Each entry states what changed and what was deliberately *not* changed.
 
| # | Correction | What changed | What was preserved |
| --- | --- | --- | --- |
| 1 | **CreateBooking / Agreement validation sequencing** | The flow is now `CreateBooking` → `ValidateAgreement` → either `AgreementValidationFailed` (no Booking created) or `AgreementValidated` → `BookingCreated`. Happy-path rows 1–2 rewritten; POL-01 restated as creation validation triggered by the incoming command; **POL-01b** added for the emission of `BookingCreated` *(both **superseded by correction 11** — they are now CVS-01 in §1.2a and are no longer Policies)*; POL-F1 restated; §1.3 rewritten; **H-03 narrowed** from an ordering question to a question of which validations are creation-blocking; both Mermaid diagrams updated with an explicit "No Booking is created" node | The challenge's happy-path wording is retained and explicitly re-read as *business-process wording*, not persistence or event ordering. Step numbering 1–10 and all existing IDs are unchanged |
| 2 | **Removed the artificial `ExpireQuotation` command** | Dropped from the derived command vocabulary and from both diagrams. Expiry is now modelled as time passing producing `QuotationExpired`, with the equivalent reading — a validity check performed by the candidate Quotation decision owner when `AcceptQuotation` arrives — stated alongside it | `QuotationExpired` is kept as a business fact. INV-04, INV-05, A-06, H-05, H-18 unchanged. No automatic re-quotation is introduced |
| 3 | **Deferred payment separated from credit validation** | POL-06 now covers credit-based confirmation only. **POL-06b** added for deferred payment with *no command asserted* *(**superseded by correction 13** — POL-06b is no longer a Policy; the branch now lives in §1.2b)*. New happy-path row **8c** with an empty command/decision-owner/event set. H-09 split into **H-09a** (what selects between the three arrangements) and **H-09b** (what satisfies deferred payment). Diagram updated | No placeholder command was invented. BR-08 remains **E**; INV-08 unchanged; H-17 retained and now explicitly distinguished from H-09b |
| 4 | **BR-12 reclassified** | New legend marker **C = Challenge-required capability**. BR-12 added to the §1.1 rules table as **C** and corrected in failure row F-8 and in both diagrams | Booking cancellation remains fully modelled as failure scenario 8. A-08 and INV-13 classifications unchanged |
| 5 | **H-20 removed entirely** | Deleted from the hotspot table, from happy-path row 5, and from the §3 Pricing row. §3.1 and §4.1 now state that no external pricing, tariff, rate, or FX system is proposed | The **External Payment Provider** remains the only externally grounded system |
| 6 | **Premature Context Map decision removed** | The §3 Pricing row no longer refers to a downstream conformist relationship. Replaced with neutral wording: pricing depends on business information originating from multiple candidate contexts, and the relationship and integration style will be decided later during Context Mapping. A closing note in §3.1 states that no Context Map patterns are asserted at this stage | The observation that Pricing draws on several contexts is kept — only the pattern label is removed |
| 7 | **Container Type statement corrected** | Replaced the "means the same thing everywhere" claim with: the terminology is shared, but whether it should use the same model, representation, and semantics across contexts has not yet been decided. The same caution added to Origin / Destination / Route | No Shared Kernel or common model is introduced |
| 8 | **`DuplicatePaymentCallbackIgnored` reclassified** | Moved out of the derived-event list into its own category: **derived processing outcome**. Restyled in both diagrams with a distinct dashed sticky. The note "this does not imply it will become a persisted or published Domain or Integration Event" appears in §0.4, in failure row F-6, and in POL-F6 | It is retained because it makes the duplicate-callback scenario legible. INV-09 and INV-10 remain the load-bearing rules |
| 9 | **Candidate status made explicit throughout** | Every decision owner in §1, §2, §3 and in both diagrams is now labelled *Candidate Aggregate*; every context is labelled *Candidate Context*. §1.3 and §4.1 state that no Aggregate, Bounded Context, or transaction boundary is fixed here | Nothing was promoted. Final boundaries are left to the next Domain Design phase |
| 10 | **Correctly reviewed conclusions left untouched** | — | `PaymentFailed` still triggers no `ReleaseCapacity` (H-08 open); Business Payment Retry still open/deferred and still distinguished from Technical Payment Retry; capacity reservation expiration still an open question (H-07); `ShipmentCreationFailed` still does not reverse `BookingConfirmed` and recovery remains an architecture decision (A-10, H-11); Cancelled Booking immutability still **P** (INV-13, H-19); Shipment cardinality still unresolved (H-16); no automatic re-quotation; no refund flow; all eight failure scenarios still represented |
 
| 11 | **POL-01 / POL-01b removed from the Policy catalogue** | Both violated the `When [Event], then [Command]` definition — POL-01 was Command → Command, POL-01b was Event → Event. They are replaced by **CVS-01** in the new **§1.2a**, described explicitly as a creation precondition / command-handling sequence and **not** an Event Storming Policy. §1.2 gains an exclusion note; §1.3, H-03, F-1, POL-F1, the Traceability Summary, and both diagrams updated. Diagrams use a distinct dashed teal sticky so CVS-01 cannot be misread as a policy | **The sequencing decision is unchanged**: `CreateBooking` → `ValidateAgreement` → either creation rejected with no `BookingCreated`, or `AgreementValidated` → `BookingCreated`. POL-F1 now scopes to the later revalidation case only (A-05), since at creation time there is no Booking and no event to react to |
| 12 | **Shipment context statement corrected** | Replaced "A-10 deliberately severs the return path: a Shipment failure does not reach back into Booking" with: A-10 states that Shipment creation failure does not automatically reverse Booking confirmation; whether the failure is communicated back to Booking or to a coordinating process remains an architectural decision | No coordinating mechanism is introduced. A-10, POL-F7, and H-11 are otherwise unchanged |
 
| 13 | **POL-06b removed from the Policy catalogue** | POL-06b violated the `When [Event], then [Command]` definition: its consequence was inaction, not a command. Deferred payment is now recorded in the new **§1.2b** as an *unresolved branch* — `CapacityReserved` → deferred-payment arrangement → **H-09b** — with **no command, event, decision owner, candidate context, or Policy** asserted. Happy-path row 8c, the policy catalogue, H-09a/H-09b, §1.3, §4.1, the Traceability Summary, and the happy-path diagram updated; the diagram uses a distinct dotted unresolved-branch sticky | **POL-05 → `InitiatePayment` and POL-06 → `ValidateCredit` are unchanged.** Deferred payment remains open and remains distinct from credit-based confirmation. No placeholder command was introduced |
 
**No new business rules were introduced and no open question was resolved**, with one deliberate exception recorded above: correction 1 resolves the *sequencing* of creation validation, as explicitly instructed. H-03 was narrowed rather than closed, because the criteria question underneath it remains open.