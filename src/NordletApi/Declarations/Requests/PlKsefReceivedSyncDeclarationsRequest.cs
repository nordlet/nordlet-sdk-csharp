using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record PlKsefReceivedSyncDeclarationsRequest
{
    [JsonPropertyName("from")]
    public DateTime? From { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
