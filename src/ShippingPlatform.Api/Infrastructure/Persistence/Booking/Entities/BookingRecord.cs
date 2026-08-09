namespace ShippingPlatform.Api.Infrastructure.Persistence.Booking.Entities;

public sealed class BookingRecord
{
    public required string BookingId { get; init; }

    public required string CustomerId { get; init; }

    public required string AgreementId { get; init; }

    public required string Origin { get; init; }

    public required string Destination { get; init; }

    public required string RequestedVoyageId { get; init; }

    public required string Status { get; init; }

    public required DateTimeOffset CreatedAt { get; init; }
}
