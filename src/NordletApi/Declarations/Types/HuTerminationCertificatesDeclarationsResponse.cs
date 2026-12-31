using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record HuTerminationCertificatesDeclarationsResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("issuedOn")]
    public required string IssuedOn { get; set; }

    [JsonPropertyName("taxYear")]
    public required long TaxYear { get; set; }

    [JsonPropertyName("terminationDate")]
    public required DateOnly TerminationDate { get; set; }

    [JsonPropertyName("terminationType")]
    public required HuTerminationCertificatesDeclarationsResponseTerminationType TerminationType { get; set; }

    [JsonPropertyName("terminationGroundLabel")]
    public required string TerminationGroundLabel { get; set; }

    [JsonPropertyName("foglalkoztatasiIgazolas")]
    public required HuTerminationCertificatesDeclarationsResponseFoglalkoztatasiIgazolas FoglalkoztatasiIgazolas { get; set; }

    [JsonPropertyName("navAdatlap")]
    public required HuTerminationCertificatesDeclarationsResponseNavAdatlap NavAdatlap { get; set; }

    [JsonPropertyName("szabadsagElszamolas")]
    public required HuTerminationCertificatesDeclarationsResponseSzabadsagElszamolas SzabadsagElszamolas { get; set; }

    [JsonPropertyName("jarulekIgazolas")]
    public required HuTerminationCertificatesDeclarationsResponseJarulekIgazolas JarulekIgazolas { get; set; }

    [JsonPropertyName("letiltasiIgazolas")]
    public required HuTerminationCertificatesDeclarationsResponseLetiltasiIgazolas LetiltasiIgazolas { get; set; }

    [JsonPropertyName("tartasiKotelezettsegAdatlap")]
    public required HuTerminationCertificatesDeclarationsResponseTartasiKotelezettsegAdatlap TartasiKotelezettsegAdatlap { get; set; }

    [JsonPropertyName("html")]
    public string? Html { get; set; }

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
