using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record LoginLinkRequestAccountRequest
{
    [JsonPropertyName("email")]
    public required string Email { get; set; }

    [JsonPropertyName("locale")]
    public LoginLinkRequestAccountRequestLocale? Locale { get; set; }

    [JsonPropertyName("acceptTerms")]
    public bool? AcceptTerms { get; set; }

    [JsonPropertyName("acceptDpa")]
    public bool? AcceptDpa { get; set; }

    [JsonPropertyName("referralCode")]
    public string? ReferralCode { get; set; }

    [JsonPropertyName("promoCode")]
    public string? PromoCode { get; set; }

    [JsonPropertyName("utmSource")]
    public string? UtmSource { get; set; }

    [JsonPropertyName("utmMedium")]
    public string? UtmMedium { get; set; }

    [JsonPropertyName("utmCampaign")]
    public string? UtmCampaign { get; set; }

    [JsonPropertyName("app")]
    public LoginLinkRequestAccountRequestApp? App { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
