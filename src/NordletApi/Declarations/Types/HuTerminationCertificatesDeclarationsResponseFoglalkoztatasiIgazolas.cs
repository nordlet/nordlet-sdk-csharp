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

    [JsonPropertyName("priorFourQuartersStart")]
    public required string PriorFourQuartersStart { get; set; }

    [JsonPropertyName("priorFourQuarters")]
    public IEnumerable<HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasPriorFourQuartersItem> PriorFourQuarters { get; set; } =
        new List<HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasPriorFourQuartersItem>();

    [JsonPropertyName("priorFourQuartersTotalBase")]
    public required string PriorFourQuartersTotalBase { get; set; }

    [JsonPropertyName("priorFourQuartersInsuredMonths")]
    public required double PriorFourQuartersInsuredMonths { get; set; }

    [JsonPropertyName("terminationRemuneration")]
    public required HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasTerminationRemuneration TerminationRemuneration { get; set; }

    [JsonPropertyName("paternityLeaveDays")]
    public required long PaternityLeaveDays { get; set; }

    [JsonPropertyName("priorEmployerPaternityLeaveDays")]
    public required long PriorEmployerPaternityLeaveDays { get; set; }

    [JsonPropertyName("parentalLeaveDays")]
    public required long ParentalLeaveDays { get; set; }

    [JsonPropertyName("priorEmployerParentalLeaveDays")]
    public required long PriorEmployerParentalLeaveDays { get; set; }

    [JsonPropertyName("tbPayerSite")]
    public required bool TbPayerSite { get; set; }

    [JsonPropertyName("tbPayerBenefits")]
    public IEnumerable<HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasTbPayerBenefitsItem> TbPayerBenefits { get; set; } =
        new List<HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasTbPayerBenefitsItem>();

    [JsonPropertyName("tbPayerDeclaration")]
    public required string TbPayerDeclaration { get; set; }

    [JsonPropertyName("unpaidLeaveOver30Days")]
    public required long UnpaidLeaveOver30Days { get; set; }

    [JsonPropertyName("unpaidLeavePeriodsOver30Days")]
    public IEnumerable<HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasUnpaidLeavePeriodsOver30DaysItem> UnpaidLeavePeriodsOver30Days { get; set; } =
        new List<HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolasUnpaidLeavePeriodsOver30DaysItem>();

    [JsonPropertyName("unpaidLeaveOver30Declaration")]
    public required string UnpaidLeaveOver30Declaration { get; set; }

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
