using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolas
    : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("employer")]
    public required HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmployer Employer { get; set; }

    [JsonPropertyName("employee")]
    public required HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmployee Employee { get; set; }

    [JsonPropertyName("employment")]
    public required HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasEmployment Employment { get; set; }

    [JsonPropertyName("priorFourQuarters")]
    public IEnumerable<HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasPriorFourQuartersItem> PriorFourQuarters { get; set; } =
        new List<HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasPriorFourQuartersItem>();

    [JsonPropertyName("priorFourQuartersTotalBase")]
    public required string PriorFourQuartersTotalBase { get; set; }

    [JsonPropertyName("priorFourQuartersInsuredMonths")]
    public required double PriorFourQuartersInsuredMonths { get; set; }

    [JsonPropertyName("paternityLeaveDays")]
    public required long PaternityLeaveDays { get; set; }

    [JsonPropertyName("parentalLeaveDays")]
    public required long ParentalLeaveDays { get; set; }

    [JsonPropertyName("unpaidLeaveOver30Days")]
    public required long UnpaidLeaveOver30Days { get; set; }

    [JsonPropertyName("ytdSummary")]
    public required HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasYtdSummary YtdSummary { get; set; }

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
