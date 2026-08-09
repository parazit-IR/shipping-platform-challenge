namespace ShippingPlatform.Modules.Booking.Domain;

public sealed class Booking : AggregateRoot
{
    private readonly List<ContainerRequest> _containerRequests = new();

    private Booking(
        BookingId id,
        CustomerId customerId,
        AgreementId agreementId,
        Origin origin,
        Destination destination,
        RequestedVoyageId requestedVoyageId,
        BookingStatus status,
        DateTimeOffset createdAt)
    {
        Id = id ?? throw new DomainValidationException("BookingId is required.");
        CustomerId = customerId ?? throw new DomainValidationException("Customer reference is required.");
        AgreementId = agreementId ?? throw new DomainValidationException("Agreement reference is required.");
        Origin = origin ?? throw new DomainValidationException("Origin is required.");
        Destination = destination ?? throw new DomainValidationException("Destination is required.");
        RequestedVoyageId = requestedVoyageId ?? throw new DomainValidationException("Requested voyage reference is required.");
        Status = status;
        CreatedAt = createdAt;
    }

    public BookingId Id { get; }

    public CustomerId CustomerId { get; }

    public AgreementId AgreementId { get; }

    public Origin Origin { get; }

    public Destination Destination { get; }

    public RequestedVoyageId RequestedVoyageId { get; }

    public BookingStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    public IReadOnlyCollection<ContainerRequest> ContainerRequests => _containerRequests.AsReadOnly();

    public static Booking Create(
        CustomerId customerId,
        AgreementId agreementId,
        Origin origin,
        Destination destination,
        RequestedVoyageId requestedVoyageId,
        DateTimeOffset? createdAt = null)
    {
        if (customerId is null)
        {
            throw new DomainValidationException("Customer reference is required.");
        }

        if (agreementId is null)
        {
            throw new DomainValidationException("Agreement reference is required.");
        }

        if (origin is null)
        {
            throw new DomainValidationException("Origin is required.");
        }

        if (destination is null)
        {
            throw new DomainValidationException("Destination is required.");
        }

        if (requestedVoyageId is null)
        {
            throw new DomainValidationException("Requested voyage reference is required.");
        }

        var booking = new Booking(
            BookingId.New(),
            customerId,
            agreementId,
            origin,
            destination,
            requestedVoyageId,
            BookingStatus.Draft,
            createdAt ?? DateTimeOffset.UtcNow);

        booking.RaiseDomainEvent(
            new BookingCreatedDomainEvent(
                booking.Id.Value,
                booking.CustomerId.Value,
                booking.AgreementId.Value,
                booking.Origin.Value,
                booking.Destination.Value,
                booking.RequestedVoyageId.Value,
                booking.CreatedAt));

        return booking;
    }

    public void RequestQuotation()
    {
        if (_containerRequests.Count == 0)
        {
            throw new DomainValidationException("At least one ContainerRequest is required before quotation can be requested.");
        }

        Status = BookingStatus.QuotationRequested;
    }
}
