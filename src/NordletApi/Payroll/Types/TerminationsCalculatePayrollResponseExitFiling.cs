using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record TerminationsCalculatePayrollResponseExitFiling : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("country")]
    public required string Country { get; set; }

    [JsonPropertyName("filingName")]
    public required string FilingName { get; set; }

    [JsonPropertyName("authority")]
    public required string Authority { get; set; }

    [JsonPropertyName("deadlineDays")]
    public required long DeadlineDays { get; set; }

    [JsonPropertyName("deadlineUnit")]
    public required TerminationsCalculatePayrollResponseExitFilingDeadlineUnit DeadlineUnit { get; set; }

    [JsonPropertyName("exitCertificate")]
    public required string ExitCertificate { get; set; }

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
