using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record HuTerminationCertificatesDeclarationsResponseJarulekIgazolas : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("taxYear")]
    public required long TaxYear { get; set; }

    [JsonPropertyName("periods")]
    public IEnumerable<HuTerminationCertificatesDeclarationsResponseJarulekIgazolasPeriodsItem> Periods { get; set; } =
        new List<HuTerminationCertificatesDeclarationsResponseJarulekIgazolasPeriodsItem>();

    [JsonPropertyName("totalContributionBase")]
    public required string TotalContributionBase { get; set; }

    [JsonPropertyName("totalContributionWithheld")]
    public required string TotalContributionWithheld { get; set; }

    [JsonPropertyName("totalFamilyContributionRelief")]
    public required string TotalFamilyContributionRelief { get; set; }

    [JsonPropertyName("totalContributionPayable")]
    public required string TotalContributionPayable { get; set; }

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
