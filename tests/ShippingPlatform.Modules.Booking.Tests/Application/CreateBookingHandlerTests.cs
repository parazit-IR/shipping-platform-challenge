using Microsoft.Extensions.Logging.Abstractions;
using BookingAggregate = ShippingPlatform.Modules.Booking.Domain.Booking;
using ShippingPlatform.Modules.Booking.Application;

namespace ShippingPlatform.Modules.Booking.Tests.Application;

public sealed class CreateBookingHandlerTests
{
    [Fact]
    public async Task HandleAsync_Succeeds_WhenCommercialEligibilitySucceeds()
    {
        var repository = new FakeBookingRepository();
        var handler = new CreateBookingHandler(
            new StubAgreementEligibilityChecker(AgreementEligibilityResult.Eligible()),
            repository,
            NullLogger<CreateBookingHandler>.Instance);

        var result = await handler.HandleAsync(
            new CreateBookingCommand(
                "customer-1",
                "agreement-1",
                "Bandar Abbas",
                "Hamburg",
                "voyage-1"),
            CancellationToken.None);

        Assert.Equal(1, repository.AddCalls);
        Assert.True(repository.SaveChangesCalled);
        Assert.NotNull(repository.LastAddedBooking);
        Assert.Equal(result.BookingId, repository.LastAddedBooking!.Id.Value);
        Assert.Single(repository.LastAddedBooking.DomainEvents);
    }

    [Fact]
    public async Task HandleAsync_Fails_WhenAgreementIsInactive()
    {
        var repository = new FakeBookingRepository();
        var handler = new CreateBookingHandler(
            new StubAgreementEligibilityChecker(
                new AgreementEligibilityResult(AgreementEligibilityStatus.AgreementInactive)),
            repository,
            NullLogger<CreateBookingHandler>.Instance);

        var exception = await Assert.ThrowsAsync<CommercialEligibilityException>(() =>
            handler.HandleAsync(
                new CreateBookingCommand(
                    "customer-1",
                    "agreement-1",
                    "Bandar Abbas",
                    "Hamburg",
                    "voyage-1"),
                CancellationToken.None));

        Assert.Equal(AgreementEligibilityStatus.AgreementInactive, exception.Status);
        Assert.Equal(0, repository.AddCalls);
        Assert.False(repository.SaveChangesCalled);
        Assert.Null(repository.LastAddedBooking);
    }

    private sealed class FakeBookingRepository : IBookingRepository
    {
        public int AddCalls { get; private set; }

        public bool SaveChangesCalled { get; private set; }

        public BookingAggregate? LastAddedBooking { get; private set; }

        public Task AddAsync(BookingAggregate booking, CancellationToken cancellationToken)
        {
            AddCalls++;
            LastAddedBooking = booking;
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            SaveChangesCalled = true;
            return Task.CompletedTask;
        }
    }

    private sealed class StubAgreementEligibilityChecker(AgreementEligibilityResult result) : IAgreementEligibilityChecker
    {
        public Task<AgreementEligibilityResult> CheckAsync(
            string customerId,
            string agreementId,
            string origin,
            string destination,
            string requestedVoyageId,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(result);
        }
    }
}
