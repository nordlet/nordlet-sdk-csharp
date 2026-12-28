using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record HuTerminationCalculateDeclarationsResponseLeaveYearsItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("year")]
    public required long Year { get; set; }

    [JsonPropertyName("entitledDaysFullYear")]
    public required long EntitledDaysFullYear { get; set; }

    [JsonPropertyName("calendarDaysEmployed")]
    public required long CalendarDaysEmployed { get; set; }

    [JsonPropertyName("calendarDaysInYear")]
    public required long CalendarDaysInYear { get; set; }

    [JsonPropertyName("proRatedEntitledDays")]
    public required double ProRatedEntitledDays { get; set; }

    [JsonPropertyName("usedDays")]
    public required string UsedDays { get; set; }

    [JsonPropertyName("unusedDays")]
    public required string UnusedDays { get; set; }

    [JsonPropertyName("source")]
    public required HuTerminationCalculateDeclarationsResponseLeaveYearsItemSource Source { get; set; }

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
