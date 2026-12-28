using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record HuTerminationCertificatesDeclarationsRequest
{
    [JsonPropertyName("employeeId")]
    public required string EmployeeId { get; set; }

    [JsonPropertyName("terminationDate")]
    public DateOnly? TerminationDate { get; set; }

    [JsonPropertyName("terminationType")]
    public HuTerminationCertificatesDeclarationsRequestTerminationType? TerminationType { get; set; }

    [JsonPropertyName("taxYear")]
    public long? TaxYear { get; set; }

    [JsonPropertyName("childrenUnder16")]
    public long? ChildrenUnder16 { get; set; }

    [JsonPropertyName("disabledChildren")]
    public long? DisabledChildren { get; set; }

    [JsonPropertyName("paternityLeaveDays")]
    public long? PaternityLeaveDays { get; set; }

    [JsonPropertyName("parentalLeaveDays")]
    public long? ParentalLeaveDays { get; set; }

    [JsonPropertyName("unpaidLeaveOver30Days")]
    public long? UnpaidLeaveOver30Days { get; set; }

    [JsonPropertyName("garnishments")]
    public IEnumerable<HuTerminationCertificatesDeclarationsRequestGarnishmentsItem>? Garnishments { get; set; }

    [JsonPropertyName("includeHtml")]
    public bool? IncludeHtml { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
