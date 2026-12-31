using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasYtdSummary
    : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("taxYear")]
    public required long TaxYear { get; set; }

    [JsonPropertyName("insurancePeriodStart")]
    public string? InsurancePeriodStart { get; set; }

    [JsonPropertyName("insurancePeriodEnd")]
    public string? InsurancePeriodEnd { get; set; }

    [JsonPropertyName("grossIncome")]
    public required string GrossIncome { get; set; }

    [JsonPropertyName("withheldSzja")]
    public required string WithheldSzja { get; set; }

    [JsonPropertyName("contributionBase")]
    public required string ContributionBase { get; set; }

    [JsonPropertyName("withheldTb")]
    public required string WithheldTb { get; set; }

    [JsonPropertyName("otherPeriodContributionBase")]
    public required string OtherPeriodContributionBase { get; set; }

    [JsonPropertyName("otherPeriodWithheldTb")]
    public required string OtherPeriodWithheldTb { get; set; }

    [JsonPropertyName("familyContributionRelief")]
    public required string FamilyContributionRelief { get; set; }

    [JsonPropertyName("payableTb")]
    public required string PayableTb { get; set; }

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
