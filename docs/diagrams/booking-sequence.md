# Booking Sequence

This diagram shows the logical coordination of the main Booking fulfilment flow. It uses Bounded Context names where domain authority matters. It is not a Microservice diagram and does not decide transport mechanisms, message brokers, HTTP contracts, or technical reliability patterns.

```mermaid
sequenceDiagram
    autonumber
    actor Customer
    participant PQ as Pricing & Quotation
    participant PM as Booking Fulfilment Process Manager
    participant CR as Commercial Relationship
    participant VC as Voyage & Capacity
    participant PS as Payment & Settlement
    participant B as Booking
    participant SE as Shipment Execution

    Customer->>PQ: AcceptQuotation
    Note over PQ: Quotation acceptance transaction\nlocal COMMIT boundary
    PQ-->>PM: QuotationAccepted

    Note over PM: Advance fulfilment from authoritative outcome

    PM->>VC: ReserveCapacity(BookingId, VoyageId, demand)
    Note over VC: Capacity reservation transaction\nlocal COMMIT boundary
    alt Capacity reserved
        VC-->>PM: CapacityReserved
    else Capacity reservation rejected
        VC-->>PM: CapacityReservationRejected
        break Stop fulfilment
            Note over PM,VC: Do not process payment\nDo not ConfirmBooking
        end
    end

    alt Immediate Payment
        PM->>PS: Process / initiate settlement
        Note over PS: Payment / settlement transaction\nlocal COMMIT boundary
        alt Payment succeeded
            PS-->>PM: PaymentSucceeded
        else Payment failed
            PS-->>PM: PaymentFailed
            break Stop fulfilment
                Note over PM,PS: Do not ConfirmBooking\nReserved-capacity consequence remains H-08
            end
        end
    else Credit
        PM->>CR: Obtain Agreement credit terms / commercial evidence (if supported)
        Note over PM,CR: Exact owner of CreditApproved evidence remains unresolved (H-17)
        alt Authoritative CreditApproved evidence exists
            PM-->>PM: Continue fulfilment
        else Credit requirements not satisfied
            break Stop fulfilment
                Note over PM,CR: Do not ConfirmBooking
            end
        end
    else Deferred Payment
        Note over PM,CR: Deferred-payment condition remains unresolved\nhotspot H-09b
        break Wait / stop fulfilment
            Note over PM,CR: Do not ConfirmBooking
        end
    end

    PM->>B: ConfirmBooking
    Note over B: Booking confirmation transaction\nlocal COMMIT boundary
    alt Booking confirmed
        B-->>PM: BookingConfirmed
    else Booking rejects / cannot confirm
        break Stop fulfilment
            Note over PM,B: Do not create Shipment
        end
    end

    PM->>SE: CreateShipment
    Note over SE: Shipment creation transaction\nlocal COMMIT boundary
    alt Shipment created
        SE-->>PM: ShipmentCreated
    else Shipment creation failed
        SE-->>PM: ShipmentCreationFailed
        Note over PM,SE: Under A-10, BookingConfirmed is not automatically reverted
    end
```
