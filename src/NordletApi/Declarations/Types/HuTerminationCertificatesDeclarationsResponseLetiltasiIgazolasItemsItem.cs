using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record HuTerminationCertificatesDeclarationsResponseLetiltasiIgazolasItemsItem
    : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("creditor")]
    public required string Creditor { get; set; }

    [JsonPropertyName("caseNumber")]
    public string? CaseNumber { get; set; }

    [JsonPropertyName("basis")]
    public string? Basis { get; set; }

    [JsonPropertyName("startDate")]
    public DateOnly? StartDate { get; set; }

    [JsonPropertyName("monthlyAmount")]
    public string? MonthlyAmount { get; set; }

    [JsonPropertyName("totalAwardedAmount")]
    public string? TotalAwardedAmount { get; set; }

    [JsonPropertyName("deductedToDate")]
    public DateOnly? DeductedToDate { get; set; }

    [JsonPropertyName("remainingAmount")]
    public string? RemainingAmount { get; set; }

    [JsonPropertyName("beneficiaryBankAccount")]
    public string? BeneficiaryBankAccount { get; set; }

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
