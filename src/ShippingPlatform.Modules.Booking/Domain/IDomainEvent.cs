namespace ShippingPlatform.Modules.Booking.Domain;

public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}
