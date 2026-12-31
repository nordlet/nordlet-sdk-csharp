using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record HuTerminationCertificatesDeclarationsResponseTartasiKotelezettsegAdatlap
    : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("hasObligations")]
    public required bool HasObligations { get; set; }

    [JsonPropertyName("obligationCount")]
    public required long ObligationCount { get; set; }

    [JsonPropertyName("items")]
    public IEnumerable<HuTerminationCertificatesDeclarationsResponseTartasiKotelezettsegAdatlapItemsItem> Items { get; set; } =
        new List<HuTerminationCertificatesDeclarationsResponseTartasiKotelezettsegAdatlapItemsItem>();

    [JsonPropertyName("declaration")]
    public required string Declaration { get; set; }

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
