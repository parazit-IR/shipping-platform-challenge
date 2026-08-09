using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using ShippingPlatform.Api.Contracts;
using ShippingPlatform.Api.Infrastructure.Persistence.Booking;
using ShippingPlatform.Api.Infrastructure.Persistence.Commercial;
using ShippingPlatform.Api.Infrastructure.Persistence.Commercial.Entities;
using ShippingPlatform.Api.IntegrationTests.Infrastructure;
using Testcontainers.PostgreSql;

namespace ShippingPlatform.Api.IntegrationTests;

public sealed class BookingsApiTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgresContainer = new PostgreSqlBuilder()
        .WithImage("postgres:16")
        .WithDatabase("shipping_platform_test")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    private ShippingPlatformApiFactory? _factory;
    private HttpClient? _client;

    [Fact]
    public async Task PostBookings_Returns201_AndPersistsDraftBooking()
    {
        await SeedCommercialDataAsync(isAgreementActive: true);

        var request = new CreateBookingRequest
        {
            CustomerId = "customer-1",
            AgreementId = "agreement-1",
            Origin = "Bandar Abbas",
            Destination = "Hamburg",
            RequestedVoyageId = "voyage-1"
        };

        var response = await _client!.PostAsJsonAsync("/api/bookings", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<CreateBookingResponse>();
        Assert.NotNull(payload);
        Assert.False(string.IsNullOrWhiteSpace(payload.BookingId));
        Assert.Equal("Draft", payload.Status);

        await using var scope = _factory!.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BookingDbContext>();
        var booking = await dbContext.Bookings.FindAsync(payload.BookingId);

        Assert.NotNull(booking);
        Assert.Equal("Draft", booking!.Status);
    }

    [Fact]
    public async Task PostBookings_WithInactiveAgreement_Returns4xx_AndDoesNotPersistBooking()
    {
        await SeedCommercialDataAsync(isAgreementActive: false);

        var request = new CreateBookingRequest
        {
            CustomerId = "customer-1",
            AgreementId = "agreement-1",
            Origin = "Bandar Abbas",
            Destination = "Hamburg",
            RequestedVoyageId = "voyage-1"
        };

        var response = await _client!.PostAsJsonAsync("/api/bookings", request);

        Assert.Equal((HttpStatusCode)422, response.StatusCode);

        await using var scope = _factory!.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BookingDbContext>();
        Assert.Empty(dbContext.Bookings);
    }

    public async Task InitializeAsync()
    {
        await _postgresContainer.StartAsync();
        _factory = new ShippingPlatformApiFactory(_postgresContainer.GetConnectionString());
        _client = _factory.CreateClient();
    }

    public async Task DisposeAsync()
    {
        if (_client is not null)
        {
            _client.Dispose();
        }

        if (_factory is not null)
        {
            await _factory.DisposeAsync();
        }

        await _postgresContainer.DisposeAsync();
    }

    private async Task SeedCommercialDataAsync(bool isAgreementActive)
    {
        await using var scope = _factory!.Services.CreateAsyncScope();
        var commercialDbContext = scope.ServiceProvider.GetRequiredService<CommercialDbContext>();
        var bookingDbContext = scope.ServiceProvider.GetRequiredService<BookingDbContext>();

        commercialDbContext.CommercialCustomers.RemoveRange(commercialDbContext.CommercialCustomers);
        commercialDbContext.CommercialAgreements.RemoveRange(commercialDbContext.CommercialAgreements);
        bookingDbContext.Bookings.RemoveRange(bookingDbContext.Bookings);

        commercialDbContext.CommercialCustomers.Add(
            new CommercialCustomerRecord
            {
                CustomerId = "customer-1",
                DisplayName = "Example Customer"
            });

        commercialDbContext.CommercialAgreements.Add(
            new CommercialAgreementRecord
            {
                AgreementId = "agreement-1",
                CustomerId = "customer-1",
                IsActive = isAgreementActive
            });

        await commercialDbContext.SaveChangesAsync();
        await bookingDbContext.SaveChangesAsync();
    }
}
