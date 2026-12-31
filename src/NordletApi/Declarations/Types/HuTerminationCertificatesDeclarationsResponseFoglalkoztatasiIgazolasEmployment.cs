using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmployment
    : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("contractNo")]
    public string? ContractNo { get; set; }

    [JsonPropertyName("contractType")]
    public HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmploymentContractType? ContractType { get; set; }

    [JsonPropertyName("employmentTypeLabel")]
    public required string EmploymentTypeLabel { get; set; }

    [JsonPropertyName("employmentCode")]
    public required string EmploymentCode { get; set; }

    [JsonPropertyName("positionTitle")]
    public string? PositionTitle { get; set; }

    [JsonPropertyName("feor")]
    public string? Feor { get; set; }

    [JsonPropertyName("weeklyHours")]
    public string? WeeklyHours { get; set; }

    [JsonPropertyName("startDate")]
    public DateOnly? StartDate { get; set; }

    [JsonPropertyName("endDate")]
    public required DateOnly EndDate { get; set; }

    [JsonPropertyName("calendarDaysDuration")]
    public long? CalendarDaysDuration { get; set; }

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
