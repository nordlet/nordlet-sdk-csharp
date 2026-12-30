using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record TerminationsCalculatePayrollRequest
{
    [JsonPropertyName("employeeId")]
    public required string EmployeeId { get; set; }

    [JsonPropertyName("terminationDate")]
    public required DateOnly TerminationDate { get; set; }

    [JsonPropertyName("unusedLeaveDays")]
    public string? UnusedLeaveDays { get; set; }

    [JsonPropertyName("leaveDivisorDays")]
    public string? LeaveDivisorDays { get; set; }

    [JsonPropertyName("severanceAmount")]
    public string? SeveranceAmount { get; set; }

    [JsonPropertyName("unworkedNoticeDays")]
    public long? UnworkedNoticeDays { get; set; }

    [JsonPropertyName("payPeriodDays")]
    public long? PayPeriodDays { get; set; }

    [JsonPropertyName("statutoryRedundancyPay")]
    public string? StatutoryRedundancyPay { get; set; }

    [JsonPropertyName("yearsOfService")]
    public string? YearsOfService { get; set; }

    [JsonPropertyName("priorYearHolidayBase")]
    public string? PriorYearHolidayBase { get; set; }

    [JsonPropertyName("currentYearHolidayBase")]
    public string? CurrentYearHolidayBase { get; set; }

    [JsonPropertyName("ytdSocialSecurityWages")]
    public string? YtdSocialSecurityWages { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
