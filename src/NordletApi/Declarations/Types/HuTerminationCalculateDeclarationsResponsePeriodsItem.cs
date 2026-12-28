using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record HuTerminationCalculateDeclarationsResponsePeriodsItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("kind")]
    public required HuTerminationCalculateDeclarationsResponsePeriodsItemKind Kind { get; set; }

    [JsonPropertyName("year")]
    public required long Year { get; set; }

    [JsonPropertyName("month")]
    public required long Month { get; set; }

    [JsonPropertyName("periodFrom")]
    public required string PeriodFrom { get; set; }

    [JsonPropertyName("periodTo")]
    public required string PeriodTo { get; set; }

    [JsonPropertyName("workingDays")]
    public required long WorkingDays { get; set; }

    [JsonPropertyName("monthWorkingDays")]
    public required long MonthWorkingDays { get; set; }

    [JsonPropertyName("baseSalary")]
    public required string BaseSalary { get; set; }

    [JsonPropertyName("dailySupplement")]
    public required string DailySupplement { get; set; }

    [JsonPropertyName("amount")]
    public required string Amount { get; set; }

    [JsonPropertyName("paymentType")]
    public required string PaymentType { get; set; }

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
