using System.Text.Json.Serialization;

namespace SANAD.Application.Features.Cases;

public sealed class CaseStatusHistoryDto
{
    public Guid Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Guid? CaseId { get; init; }

    public required string FromStatus { get; init; }

    public required string ToStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ReviewerId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Reason { get; init; }

    public DateTime ChangedAt { get; init; }
}
