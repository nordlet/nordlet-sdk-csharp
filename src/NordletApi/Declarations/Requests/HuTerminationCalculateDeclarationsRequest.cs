using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record HuTerminationCalculateDeclarationsRequest
{
    [JsonPropertyName("employeeId")]
    public required string EmployeeId { get; set; }

    [JsonPropertyName("terminationType")]
    public HuTerminationCalculateDeclarationsRequestTerminationType? TerminationType { get; set; }

    [JsonPropertyName("terminationDate")]
    public required DateOnly TerminationDate { get; set; }

    [JsonPropertyName("payDate")]
    public required DateOnly PayDate { get; set; }

    [JsonPropertyName("noticeDate")]
    public DateOnly? NoticeDate { get; set; }

    [JsonPropertyName("releaseFrom")]
    public DateOnly? ReleaseFrom { get; set; }

    [JsonPropertyName("salaryChanges")]
    public IEnumerable<HuTerminationCalculateDeclarationsRequestSalaryChangesItem>? SalaryChanges { get; set; }

    [JsonPropertyName("childrenUnder16")]
    public long? ChildrenUnder16 { get; set; }

    [JsonPropertyName("disabledChildren")]
    public long? DisabledChildren { get; set; }

    [JsonPropertyName("severanceMonths")]
    public long? SeveranceMonths { get; set; }

    [JsonPropertyName("includeWorkedPeriod")]
    public bool? IncludeWorkedPeriod { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
