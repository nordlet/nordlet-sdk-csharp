using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasTerminationRemuneration
    : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("baseWage")]
    public string? BaseWage { get; set; }

    [JsonPropertyName("absenceFee")]
    public string? AbsenceFee { get; set; }

    [JsonPropertyName("otherEntitlements")]
    public IEnumerable<HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasTerminationRemunerationOtherEntitlementsItem> OtherEntitlements { get; set; } =
        new List<HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasTerminationRemunerationOtherEntitlementsItem>();

    [JsonPropertyName("severanceAmount")]
    public required string SeveranceAmount { get; set; }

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
