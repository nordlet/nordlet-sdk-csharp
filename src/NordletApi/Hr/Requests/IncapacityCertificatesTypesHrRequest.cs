using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record IncapacityCertificatesTypesHrRequest
{
    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
