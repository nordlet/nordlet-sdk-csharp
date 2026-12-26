using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record FeedbackSubmitAccountRequest
{
    [JsonPropertyName("message")]
    public required string Message { get; set; }

    [JsonPropertyName("category")]
    public FeedbackSubmitAccountRequestCategory? Category { get; set; }

    [JsonPropertyName("source")]
    public FeedbackSubmitAccountRequestSource? Source { get; set; }

    [JsonPropertyName("operation")]
    public string? Operation { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
