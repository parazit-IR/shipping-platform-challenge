using BookingAggregate = ShippingPlatform.Modules.Booking.Domain.Booking;
using ShippingPlatform.Modules.Booking.Domain;

namespace ShippingPlatform.Modules.Booking.Tests.Domain;

public sealed class BookingTests
{
    [Fact]
    public void Create_Succeeds_WithValidInputs_AndRaisesExactlyOneBookingCreatedEvent()
    {
        var booking = BookingAggregate.Create(
            CustomerId.Create("customer-1"),
            AgreementId.Create("agreement-1"),
            Origin.Create("Bandar Abbas"),
            Destination.Create("Hamburg"),
            RequestedVoyageId.Create("voyage-1"),
            new DateTimeOffset(2026, 8, 9, 10, 0, 0, TimeSpan.Zero));

        Assert.Equal(BookingStatus.Draft, booking.Status);
        Assert.Equal("Bandar Abbas", booking.Origin.Value);
        Assert.Equal("Hamburg", booking.Destination.Value);

        var domainEvent = Assert.Single(booking.DomainEvents);
        var bookingCreated = Assert.IsType<BookingCreatedDomainEvent>(domainEvent);
        Assert.Equal(booking.Id.Value, bookingCreated.BookingId);
        Assert.Equal("customer-1", bookingCreated.CustomerId);
        Assert.Equal("agreement-1", bookingCreated.AgreementId);
        Assert.Equal("Bandar Abbas", bookingCreated.Origin);
        Assert.Equal("Hamburg", bookingCreated.Destination);
    }

    [Fact]
    public void Create_RejectsMissingCustomerReference()
    {
        var exception = Assert.Throws<DomainValidationException>(() =>
            BookingAggregate.Create(
                null!,
                AgreementId.Create("agreement-1"),
                Origin.Create("Bandar Abbas"),
                Destination.Create("Hamburg"),
                RequestedVoyageId.Create("voyage-1")));

        Assert.Equal("Customer reference is required.", exception.Message);
    }

    [Fact]
    public void Create_RejectsMissingAgreementReference()
    {
        var exception = Assert.Throws<DomainValidationException>(() =>
            BookingAggregate.Create(
                CustomerId.Create("customer-1"),
                null!,
                Origin.Create("Bandar Abbas"),
                Destination.Create("Hamburg"),
                RequestedVoyageId.Create("voyage-1")));

        Assert.Equal("Agreement reference is required.", exception.Message);
    }

    [Fact]
    public void RequestQuotation_RejectsWhenContainerRequestsAreMissing()
    {
        var booking = BookingAggregate.Create(
            CustomerId.Create("customer-1"),
            AgreementId.Create("agreement-1"),
            Origin.Create("Bandar Abbas"),
            Destination.Create("Hamburg"),
            RequestedVoyageId.Create("voyage-1"));

        var exception = Assert.Throws<DomainValidationException>(booking.RequestQuotation);

        Assert.Equal(
            "At least one ContainerRequest is required before quotation can be requested.",
            exception.Message);
    }
}
