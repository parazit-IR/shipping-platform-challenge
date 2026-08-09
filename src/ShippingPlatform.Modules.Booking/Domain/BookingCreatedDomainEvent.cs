namespace ShippingPlatform.Modules.Booking.Domain;

public sealed record BookingCreatedDomainEvent(
    string BookingId,
    string CustomerId,
    string AgreementId,
    string Origin,
    string Destination,
    string RequestedVoyageId,
    DateTimeOffset OccurredAt) : IDomainEvent;
