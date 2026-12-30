using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record IncapacityCertificatesUpdateHrRequest
{
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    [JsonPropertyName("series")]
    public string? Series { get; set; }

    [JsonPropertyName("number")]
    public string? Number { get; set; }

    [JsonPropertyName("fromDate")]
    public DateOnly? FromDate { get; set; }

    [JsonPropertyName("toDate")]
    public DateOnly? ToDate { get; set; }

    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("reason")]
    public string? Reason { get; set; }

    [JsonPropertyName("notes")]
    public string? Notes { get; set; }

    [JsonPropertyName("referenceBaseOverride")]
    public string? ReferenceBaseOverride { get; set; }

    [JsonPropertyName("subrogation")]
    public bool? Subrogation { get; set; }

    [JsonPropertyName("stateBenefitAmount")]
    public string? StateBenefitAmount { get; set; }

    [JsonPropertyName("priorLinkedCertId")]
    public string? PriorLinkedCertId { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
