namespace ShippingPlatform.Modules.Booking.Application;

public sealed record CreateBookingCommand(
    string CustomerId,
    string AgreementId,
    string Origin,
    string Destination,
    string RequestedVoyageId);
