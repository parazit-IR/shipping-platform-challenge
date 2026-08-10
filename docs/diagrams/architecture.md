# High-Level Architecture

This diagram shows the logical architecture of the selected Modular Monolith. `ShippingPlatform.Api` is the executable Host and Composition Root. `Booking` and the current minimal `Commercial` capability are implemented in the present source slice, while `Pricing`, `Voyage`, `Payment`, and `Shipment` are architecturally designed but not implemented in the current code. The diagram shows logical module boundaries and explicit contracts inside one deployable application; it is not a Microservice deployment topology.

```mermaid
flowchart TB
    Client["External Client"]

    subgraph Monolith["Shipping Platform - One Deployable Modular Monolith"]
        Api["ShippingPlatform.Api<br/>Executable Host / Composition Root<br/>HTTP Hosting / Runtime Configuration"]

        ContractNote["Cross-module interaction through explicit contracts<br/>No shared Domain objects across module boundaries"]
        HexNote["Lightweight Hexagonal Architecture pattern inside modules<br/>Infrastructure / Adapters -> Application -> Domain"]
        CompositionNote["Host wires module entry points and contract adapters<br/>It is the composition boundary"]

        subgraph Implemented["Implemented in current source slice"]
            direction LR

            subgraph Commercial["Commercial Module"]
                direction TB
                CommercialStatus["Minimal capability implemented"]
                CommercialAdapters["Infrastructure / Adapters"]
                CommercialApplication["Application"]
                CommercialDomain["Domain"]
                CommercialContracts["Published / consumed contracts"]
                CommercialAdapters --> CommercialApplication --> CommercialDomain
                CommercialContracts --> CommercialApplication
            end

            subgraph Booking["Booking Module"]
                direction TB
                BookingStatus["Implemented"]
                BookingAdapters["Infrastructure / Adapters"]
                BookingApplication["Application"]
                BookingDomain["Domain"]
                BookingContracts["Published / consumed contracts"]
                BookingProcessManager["BookingFulfilmentProcessManager<br/>Designed only / Not implemented"]
                BookingAdapters --> BookingApplication --> BookingDomain
                BookingContracts --> BookingApplication
                BookingProcessManager -.-> BookingApplication
            end
        end

        subgraph Designed["Architecturally designed, not implemented in current source slice"]
            direction LR

            subgraph Pricing["Pricing Module"]
                direction TB
                PricingStatus["Designed only"]
                PricingAdapters["Infrastructure / Adapters"]
                PricingApplication["Application"]
                PricingDomain["Domain"]
                PricingContracts["Published / consumed contracts"]
                PricingAdapters -.-> PricingApplication -.-> PricingDomain
                PricingContracts -.-> PricingApplication
            end

            subgraph Voyage["Voyage Module"]
                direction TB
                VoyageStatus["Designed only"]
                VoyageAdapters["Infrastructure / Adapters"]
                VoyageApplication["Application"]
                VoyageDomain["Domain"]
                VoyageContracts["Published / consumed contracts"]
                VoyageAdapters -.-> VoyageApplication -.-> VoyageDomain
                VoyageContracts -.-> VoyageApplication
            end

            subgraph Payment["Payment Module"]
                direction TB
                PaymentStatus["Designed only"]
                PaymentAdapters["Infrastructure / Adapters"]
                PaymentApplication["Application"]
                PaymentDomain["Domain"]
                PaymentContracts["Published / consumed contracts"]
                PaymentAdapters -.-> PaymentApplication -.-> PaymentDomain
                PaymentContracts -.-> PaymentApplication
            end

            subgraph Shipment["Shipment Module"]
                direction TB
                ShipmentStatus["Designed only"]
                ShipmentAdapters["Infrastructure / Adapters"]
                ShipmentApplication["Application"]
                ShipmentDomain["Domain"]
                ShipmentContracts["Published / consumed contracts"]
                ShipmentAdapters -.-> ShipmentApplication -.-> ShipmentDomain
                ShipmentContracts -.-> ShipmentApplication
            end
        end

        Api --> ContractNote
        Api --> HexNote
        Api --> CompositionNote
        Api --> CommercialApplication
        Api --> BookingApplication
        Api -.-> PricingApplication
        Api -.-> VoyageApplication
        Api -.-> PaymentApplication
        Api -.-> ShipmentApplication

        EligibilityContract["Agreement eligibility contract / adapter"]
        BookingApplication -->|"request explicit capability"| EligibilityContract
        EligibilityContract --> CommercialApplication

        Outbox["Outbox-based durable continuation infrastructure<br/>Designed only / Not implemented"]
        BookingProcessManager -.-> Outbox
    end

    subgraph Database["One PostgreSQL physical database"]
        BookingSchema["booking schema<br/>owned by BookingDbContext"]
        CommercialSchema["commercial schema<br/>owned by CommercialDbContext"]
    end

    Client --> Api
    BookingAdapters --> BookingSchema
    CommercialAdapters --> CommercialSchema
```

Microservice-ready means the design preserves extraction-friendly module, domain, contract, and persistence boundaries. It does not mean the system is currently deployed as Microservices.
