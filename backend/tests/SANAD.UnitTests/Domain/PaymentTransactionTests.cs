using SANAD.Domain.Models;

namespace SANAD.UnitTests.Domain;

public class PaymentTransactionTests
{
    [Fact]
    public void Create_SetsFieldsWithoutWebhookData()
    {
        var donationId = Guid.NewGuid();

        var transaction = PaymentTransaction.Create(donationId, "gateway", "ref-1", "Initiated");

        Assert.NotEqual(Guid.Empty, transaction.Id);
        Assert.Equal(donationId, transaction.DonationId);
        Assert.Equal("gateway", transaction.Gateway);
        Assert.Equal("ref-1", transaction.GatewayRef);
        Assert.Equal("Initiated", transaction.Status);
        Assert.Null(transaction.PayloadHash);
        Assert.Null(transaction.WebhookReceivedAt);
    }

    [Fact]
    public void Create_RejectsEmptyDonationId()
    {
        Assert.Throws<ArgumentException>(() => PaymentTransaction.Create(Guid.Empty, "gateway", "ref-1", "Initiated"));
    }

    [Theory]
    [InlineData("", "ref-1", "Initiated")]
    [InlineData("gateway", " ", "Initiated")]
    [InlineData("gateway", "ref-1", "")]
    public void Create_RejectsBlankText(string gateway, string gatewayRef, string status)
    {
        Assert.Throws<ArgumentException>(() => PaymentTransaction.Create(Guid.NewGuid(), gateway, gatewayRef, status));
    }

    [Fact]
    public void RecordWebhook_StoresStatusHashAndTime()
    {
        var transaction = PaymentTransaction.Create(Guid.NewGuid(), "gateway", "ref-1", "Initiated");
        var at = new DateTime(2026, 11, 30, 11, 0, 0, DateTimeKind.Utc);

        transaction.RecordWebhook("Confirmed", "hash-1", at);

        Assert.Equal("Confirmed", transaction.Status);
        Assert.Equal("hash-1", transaction.PayloadHash);
        Assert.Equal(at, transaction.WebhookReceivedAt);
    }

    [Fact]
    public void RecordWebhook_RejectsBlankHash()
    {
        var transaction = PaymentTransaction.Create(Guid.NewGuid(), "gateway", "ref-1", "Initiated");

        Assert.Throws<ArgumentException>(() => transaction.RecordWebhook("Confirmed", "", DateTime.UtcNow));
    }
}
