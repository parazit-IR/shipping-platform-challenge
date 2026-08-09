using ShippingPlatform.Modules.Booking.Domain;

namespace ShippingPlatform.Modules.Booking.Tests.Domain;

public sealed class ValueObjectTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void CustomerId_RejectsBlankValue(string value)
    {
        Assert.Throws<DomainValidationException>(() => CustomerId.Create(value));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void AgreementId_RejectsBlankValue(string value)
    {
        Assert.Throws<DomainValidationException>(() => AgreementId.Create(value));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Origin_RejectsBlankValue(string value)
    {
        Assert.Throws<DomainValidationException>(() => Origin.Create(value));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Destination_RejectsBlankValue(string value)
    {
        Assert.Throws<DomainValidationException>(() => Destination.Create(value));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void RequestedVoyageId_RejectsBlankValue(string value)
    {
        Assert.Throws<DomainValidationException>(() => RequestedVoyageId.Create(value));
    }
}
