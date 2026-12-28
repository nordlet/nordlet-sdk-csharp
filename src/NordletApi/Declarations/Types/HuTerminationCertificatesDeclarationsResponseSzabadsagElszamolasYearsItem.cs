using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record HuTerminationCertificatesDeclarationsResponseSzabadsagElszamolasYearsItem
    : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("year")]
    public required long Year { get; set; }

    [JsonPropertyName("fullYearEntitledDays")]
    public required long FullYearEntitledDays { get; set; }

    [JsonPropertyName("proRatedEntitledDays")]
    public required double ProRatedEntitledDays { get; set; }

    [JsonPropertyName("usedDays")]
    public required string UsedDays { get; set; }

    [JsonPropertyName("remainingDays")]
    public required string RemainingDays { get; set; }

    [JsonPropertyName("source")]
    public required HuTerminationCertificatesDeclarationsResponseSzabadsagElszamolasYearsItemSource Source { get; set; }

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
