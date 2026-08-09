namespace ShippingPlatform.Modules.Booking.Domain;

public sealed class DomainValidationException(string message) : Exception(message);
