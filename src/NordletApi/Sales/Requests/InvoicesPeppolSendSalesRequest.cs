using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record InvoicesPeppolSendSalesRequest
{
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The `sha256` that `sales/invoices/peppol-xml` returned for the approved file, as 64 hexadecimal characters
    /// </summary>
    [JsonPropertyName("expectedSha256")]
    public string? ExpectedSha256 { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
