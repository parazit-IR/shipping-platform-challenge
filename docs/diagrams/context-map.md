# Context Map

This diagram is the strategic DDD Context Map for the reviewed Bounded Contexts. It shows business-boundary authority and dependency relationships. It is not a service diagram, network topology, event topology, database diagram, or module dependency graph.

```mermaid
flowchart LR
    CR["Commercial Relationship"]
    B["Booking"]
    PQ["Pricing & Quotation"]
    VC["Voyage & Capacity"]
    PS["Payment & Settlement"]
    SE["Shipment Execution"]

    CR -->|"Authoritative: Customer existence / Agreement eligibility / Agreement terms"| B
    B -->|"Pricing request facts: Customer ref / Agreement ref / route / Voyage / container demand"| PQ
    PQ -->|"Authoritative: Quotation result / validity / acceptance outcome"| B

    CR -->|"Authoritative commercial facts for pricing: discounts / constraints / applicable terms"| PQ

    B -->|"Capacity request: Booking identity / requested Voyage / demand"| VC
    VC -->|"Authoritative: reservation result / release result / capacity outcome"| B

    B -->|"Settlement need or reference where applicable"| PS
    PS -->|"Authoritative: settlement outcome"| B

    B -->|"Authoritative: confirmed Booking evidence"| SE
```

Legend:

- Arrow meaning: the source context is authoritative for the labeled business decision or information crossing the boundary.
- Arrow direction alone does not assert a formal DDD Upstream/Downstream strategic relationship pattern.
- Contract shape: contract data crosses boundaries; internal Domain objects do not.
- Cross-context references: IDs are references only, not Aggregate navigation.
- Strategic scope only: no transport, runtime, API, messaging, or database decisions are implied.
