using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record RunsPayslipPdfPayrollResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("fileName")]
    public required string FileName { get; set; }

    [JsonPropertyName("contentType")]
    public required RunsPayslipPdfPayrollResponseContentType ContentType { get; set; }

    /// <summary>
    /// Base64-encoded PDF document
    /// </summary>
    [JsonPropertyName("data")]
    public required string Data { get; set; }

    [JsonPropertyName("status")]
    public required RunsPayslipPdfPayrollResponseStatus Status { get; set; }

    [JsonPropertyName("employeeCount")]
    public required long EmployeeCount { get; set; }

    [JsonPropertyName("pages")]
    public IEnumerable<RunsPayslipPdfPayrollResponsePagesItem> Pages { get; set; } =
        new List<RunsPayslipPdfPayrollResponsePagesItem>();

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
