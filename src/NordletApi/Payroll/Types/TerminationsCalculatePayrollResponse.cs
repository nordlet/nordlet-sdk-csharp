using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record TerminationsCalculatePayrollResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("countryCode")]
    public required string CountryCode { get; set; }

    [JsonPropertyName("employeeId")]
    public required string EmployeeId { get; set; }

    [JsonPropertyName("terminationDate")]
    public required DateOnly TerminationDate { get; set; }

    [JsonPropertyName("monthlyBaseSalary")]
    public required string MonthlyBaseSalary { get; set; }

    [JsonPropertyName("unusedLeaveDays")]
    public required string UnusedLeaveDays { get; set; }

    [JsonPropertyName("unusedLeavePayout")]
    public required string UnusedLeavePayout { get; set; }

    [JsonPropertyName("severanceAmount")]
    public required string SeveranceAmount { get; set; }

    [JsonPropertyName("totalTerminationGross")]
    public required string TotalTerminationGross { get; set; }

    [JsonPropertyName("countryBreakdown")]
    public Dictionary<string, string>? CountryBreakdown { get; set; }

    [JsonPropertyName("exitFiling")]
    public required TerminationsCalculatePayrollResponseExitFiling ExitFiling { get; set; }

    [JsonPropertyName("exitFilingPayload")]
    public required TerminationsCalculatePayrollResponseExitFilingPayload ExitFilingPayload { get; set; }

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
