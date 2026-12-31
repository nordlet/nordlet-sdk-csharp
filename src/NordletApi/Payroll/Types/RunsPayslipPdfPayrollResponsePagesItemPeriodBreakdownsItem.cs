using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record RunsPayslipPdfPayrollResponsePagesItemPeriodBreakdownsItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("period")]
    public required string Period { get; set; }

    [JsonPropertyName("periodFrom")]
    public required string PeriodFrom { get; set; }

    [JsonPropertyName("periodTo")]
    public required string PeriodTo { get; set; }

    [JsonPropertyName("gross")]
    public required string Gross { get; set; }

    [JsonPropertyName("taxableGross")]
    public required string TaxableGross { get; set; }

    [JsonPropertyName("nonTaxableAdditions")]
    public required string NonTaxableAdditions { get; set; }

    [JsonPropertyName("incomeTax")]
    public required string IncomeTax { get; set; }

    [JsonPropertyName("employeeContributions")]
    public required string EmployeeContributions { get; set; }

    [JsonPropertyName("employerContributions")]
    public required string EmployerContributions { get; set; }

    [JsonPropertyName("postTaxDeductions")]
    public required string PostTaxDeductions { get; set; }

    [JsonPropertyName("net")]
    public required string Net { get; set; }

    [JsonPropertyName("items")]
    public IEnumerable<RunsPayslipPdfPayrollResponsePagesItemPeriodBreakdownsItemItemsItem> Items { get; set; } =
        new List<RunsPayslipPdfPayrollResponsePagesItemPeriodBreakdownsItemItemsItem>();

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
