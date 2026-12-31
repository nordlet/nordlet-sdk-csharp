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

    [JsonPropertyName("salaryChanges")]
    public IEnumerable<HuTerminationCertificatesDeclarationsRequestSalaryChangesItem>? SalaryChanges { get; set; }

    [JsonPropertyName("employerTeaorCode")]
    public string? EmployerTeaorCode { get; set; }

    [JsonPropertyName("predecessorEmployer")]
    public HuTerminationCertificatesDeclarationsRequestPredecessorEmployer? PredecessorEmployer { get; set; }

    [JsonPropertyName("employeeDetails")]
    public HuTerminationCertificatesDeclarationsRequestEmployeeDetails? EmployeeDetails { get; set; }

    [JsonPropertyName("terminationWage")]
    public string? TerminationWage { get; set; }

    [JsonPropertyName("absenceFee")]
    public string? AbsenceFee { get; set; }

    [JsonPropertyName("otherEntitlements")]
    public IEnumerable<HuTerminationCertificatesDeclarationsRequestOtherEntitlementsItem>? OtherEntitlements { get; set; }

    [JsonPropertyName("severanceAmount")]
    public string? SeveranceAmount { get; set; }

    [JsonPropertyName("childrenUnder16")]
    public long? ChildrenUnder16 { get; set; }

    [JsonPropertyName("disabledChildren")]
    public long? DisabledChildren { get; set; }

    [JsonPropertyName("paternityLeaveDays")]
    public long? PaternityLeaveDays { get; set; }

    [JsonPropertyName("priorEmployerPaternityLeaveDays")]
    public long? PriorEmployerPaternityLeaveDays { get; set; }

    [JsonPropertyName("parentalLeaveDays")]
    public long? ParentalLeaveDays { get; set; }

    [JsonPropertyName("priorEmployerParentalLeaveDays")]
    public long? PriorEmployerParentalLeaveDays { get; set; }

    [JsonPropertyName("tbPayerSite")]
    public bool? TbPayerSite { get; set; }

    [JsonPropertyName("tbPayerBenefits")]
    public IEnumerable<HuTerminationCertificatesDeclarationsRequestTbPayerBenefitsItem>? TbPayerBenefits { get; set; }

    [JsonPropertyName("unpaidLeaveOver30Days")]
    public long? UnpaidLeaveOver30Days { get; set; }

    [JsonPropertyName("unpaidLeavePeriodsOver30Days")]
    public IEnumerable<HuTerminationCertificatesDeclarationsRequestUnpaidLeavePeriodsOver30DaysItem>? UnpaidLeavePeriodsOver30Days { get; set; }

    [JsonPropertyName("garnishments")]
    public IEnumerable<HuTerminationCertificatesDeclarationsRequestGarnishmentsItem>? Garnishments { get; set; }

    [JsonPropertyName("courtMaintenanceObligations")]
    public IEnumerable<HuTerminationCertificatesDeclarationsRequestCourtMaintenanceObligationsItem>? CourtMaintenanceObligations { get; set; }

    [JsonPropertyName("includeHtml")]
    public bool? IncludeHtml { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
