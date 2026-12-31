using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record HuTerminationCertificatesDeclarationsResponseTartasiKotelezettsegAdatlapItemsItem
    : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("decisionNumber")]
    public required string DecisionNumber { get; set; }

    [JsonPropertyName("courtName")]
    public string? CourtName { get; set; }

    [JsonPropertyName("beneficiary")]
    public required string Beneficiary { get; set; }

    [JsonPropertyName("beneficiaryBankAccount")]
    public string? BeneficiaryBankAccount { get; set; }

    [JsonPropertyName("monthlyAmount")]
    public string? MonthlyAmount { get; set; }

    [JsonPropertyName("totalAwardedAmount")]
    public string? TotalAwardedAmount { get; set; }

    [JsonPropertyName("deductedToDate")]
    public DateOnly? DeductedToDate { get; set; }

    [JsonPropertyName("arrearsAmount")]
    public string? ArrearsAmount { get; set; }

    [JsonPropertyName("startDate")]
    public DateOnly? StartDate { get; set; }

    [JsonPropertyName("notes")]
    public string? Notes { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
