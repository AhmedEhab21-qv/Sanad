using SANAD.Domain.Enums;

namespace SANAD.Domain.Entities;

/// <summary>
/// Immutable financial ledger record. Exactly one of DonationId, AllocationId, PayoutId is set,
/// and it must match EntryType (DR-16). Amount signs and accounting semantics are UNRESOLVED,
/// so no sign rule is enforced here. Never updated or deleted.
/// </summary>
public class LedgerEntry
{
    private LedgerEntry()
    {
    }

    public Guid Id { get; private set; }

    public LedgerEntryType EntryType { get; private set; }

    public decimal Amount { get; private set; }

    public Guid? DonationId { get; private set; }

    public Guid? AllocationId { get; private set; }

    public Guid? PayoutId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public static LedgerEntry Create(
        LedgerEntryType entryType,
        decimal amount,
        Guid? donationId,
        Guid? allocationId,
        Guid? payoutId,
        DateTime createdAt)
    {
        var references = (donationId.HasValue ? 1 : 0)
                         + (allocationId.HasValue ? 1 : 0)
                         + (payoutId.HasValue ? 1 : 0);

        if (references != 1)
        {
            throw new ArgumentException(
                "A ledger entry must reference exactly one of Donation, Allocation, or Payout.");
        }

        var matches = entryType switch
        {
            LedgerEntryType.Donation or LedgerEntryType.Fee or LedgerEntryType.Refund => donationId.HasValue,
            LedgerEntryType.Allocation => allocationId.HasValue,
            LedgerEntryType.Payout => payoutId.HasValue,
            _ => false
        };

        if (!matches)
        {
            throw new ArgumentException(
                $"EntryType '{entryType}' does not match the populated reference.");
        }

        return new LedgerEntry
        {
            Id = Guid.NewGuid(),
            EntryType = entryType,
            Amount = amount,
            DonationId = donationId,
            AllocationId = allocationId,
            PayoutId = payoutId,
            CreatedAt = createdAt
        };
    }
}
