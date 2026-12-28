using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record HuTerminationCertificatesDeclarationsResponseLetiltasiIgazolas : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("hasGarnishments")]
    public required bool HasGarnishments { get; set; }

    [JsonPropertyName("items")]
    public IEnumerable<HuTerminationCertificatesDeclarationsResponseLetiltasiIgazolasItemsItem> Items { get; set; } =
        new List<HuTerminationCertificatesDeclarationsResponseLetiltasiIgazolasItemsItem>();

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
