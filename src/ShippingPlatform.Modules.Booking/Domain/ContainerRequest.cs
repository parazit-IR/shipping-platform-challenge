namespace ShippingPlatform.Modules.Booking.Domain;

public sealed record ContainerRequest(
    string ContainerType,
    string ContainerSize,
    int Quantity,
    decimal Weight);
