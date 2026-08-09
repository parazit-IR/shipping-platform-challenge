using Microsoft.EntityFrameworkCore;
using ShippingPlatform.Api.ErrorHandling;
using ShippingPlatform.Api.Infrastructure.Booking;
using ShippingPlatform.Api.Infrastructure.Persistence;
using ShippingPlatform.Api.Infrastructure.Persistence.Booking;
using ShippingPlatform.Api.Infrastructure.Persistence.Commercial;
using ShippingPlatform.Modules.Booking.Application;
using ShippingPlatform.Modules.Commercial.Application;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddDbContext<BookingDbContext>((serviceProvider, options) =>
{
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("ShippingPlatform")
        ?? throw new InvalidOperationException("Connection string 'ShippingPlatform' is not configured.");

    options.UseNpgsql(connectionString);
});
builder.Services.AddDbContext<CommercialDbContext>((serviceProvider, options) =>
{
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("ShippingPlatform")
        ?? throw new InvalidOperationException("Connection string 'ShippingPlatform' is not configured.");

    options.UseNpgsql(connectionString);
});

builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<IAgreementEligibilityChecker, AgreementEligibilityCheckerAdapter>();
builder.Services.AddScoped<ICommercialRelationshipReader, CommercialRelationshipReader>();
builder.Services.AddScoped<IAgreementEligibilityService, AgreementEligibilityService>();
builder.Services.AddScoped<CreateBookingHandler>();
builder.Services.AddHostedService<DatabaseInitializationHostedService>();

var app = builder.Build();

app.UseExceptionHandler();
app.MapControllers();

app.Run();

public partial class Program;
