using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record HuKivaPreviewDeclarationsRequest
{
    /// <summary>
    /// Quarterly advance period (e.g. `2026-Q4`) or annual tax year (`2026`)
    /// </summary>
    [JsonPropertyName("period")]
    public required string Period { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
