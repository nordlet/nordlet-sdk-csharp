using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record HuTerminationCertificatesDeclarationsResponseNavAdatlap : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("taxYear")]
    public required long TaxYear { get; set; }

    [JsonPropertyName("combinedTaxBase")]
    public required string CombinedTaxBase { get; set; }

    [JsonPropertyName("wageIncome")]
    public required string WageIncome { get; set; }

    [JsonPropertyName("otherDependentIncome")]
    public required string OtherDependentIncome { get; set; }

    [JsonPropertyName("allowances")]
    public Dictionary<string, string> Allowances { get; set; } = new Dictionary<string, string>();

    [JsonPropertyName("totalAllowances")]
    public required string TotalAllowances { get; set; }

    [JsonPropertyName("taxBase")]
    public required string TaxBase { get; set; }

    [JsonPropertyName("withheldSzja")]
    public required string WithheldSzja { get; set; }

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
