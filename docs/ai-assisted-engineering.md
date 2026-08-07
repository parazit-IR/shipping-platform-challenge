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
