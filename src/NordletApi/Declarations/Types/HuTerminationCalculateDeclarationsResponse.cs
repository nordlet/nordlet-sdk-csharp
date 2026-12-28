using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record HuTerminationCalculateDeclarationsResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("employeeId")]
    public required string EmployeeId { get; set; }

    [JsonPropertyName("employeeName")]
    public required string EmployeeName { get; set; }

    [JsonPropertyName("contractId")]
    public required string ContractId { get; set; }

    [JsonPropertyName("contractNo")]
    public required string ContractNo { get; set; }

    [JsonPropertyName("terminationType")]
    public required HuTerminationCalculateDeclarationsResponseTerminationType TerminationType { get; set; }

    [JsonPropertyName("releaseFrom")]
    public string? ReleaseFrom { get; set; }

    [JsonPropertyName("terminationDate")]
    public required DateOnly TerminationDate { get; set; }

    [JsonPropertyName("payDate")]
    public required DateOnly PayDate { get; set; }

    [JsonPropertyName("payoutYear")]
    public required long PayoutYear { get; set; }

    [JsonPropertyName("payoutMonth")]
    public required long PayoutMonth { get; set; }

    [JsonPropertyName("dailySupplementAverage")]
    public required string DailySupplementAverage { get; set; }

    [JsonPropertyName("periods")]
    public IEnumerable<HuTerminationCalculateDeclarationsResponsePeriodsItem> Periods { get; set; } =
        new List<HuTerminationCalculateDeclarationsResponsePeriodsItem>();

    [JsonPropertyName("leaveYears")]
    public IEnumerable<HuTerminationCalculateDeclarationsResponseLeaveYearsItem> LeaveYears { get; set; } =
        new List<HuTerminationCalculateDeclarationsResponseLeaveYearsItem>();

    [JsonPropertyName("totalUnusedLeaveDays")]
    public required string TotalUnusedLeaveDays { get; set; }

    [JsonPropertyName("leavePayoutDailyRate")]
    public required string LeavePayoutDailyRate { get; set; }

    [JsonPropertyName("leavePayoutAmount")]
    public required string LeavePayoutAmount { get; set; }

    [JsonPropertyName("severanceMonths")]
    public required long SeveranceMonths { get; set; }

    [JsonPropertyName("severanceAmount")]
    public required string SeveranceAmount { get; set; }

    [JsonPropertyName("gross")]
    public required string Gross { get; set; }

    [JsonPropertyName("additions")]
    public IEnumerable<HuTerminationCalculateDeclarationsResponseAdditionsItem> Additions { get; set; } =
        new List<HuTerminationCalculateDeclarationsResponseAdditionsItem>();

    [JsonPropertyName("totalGross")]
    public required string TotalGross { get; set; }

    [JsonPropertyName("taxPreview")]
    public required HuTerminationCalculateDeclarationsResponseTaxPreview TaxPreview { get; set; }

    [JsonPropertyName("warnings")]
    public IEnumerable<string> Warnings { get; set; } = new List<string>();

    [JsonPropertyName("source")]
    public required string Source { get; set; }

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
