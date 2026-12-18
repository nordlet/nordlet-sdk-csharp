using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record ItemsUpdateCatalogRequest
{
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    [JsonPropertyName("type")]
    public ItemsUpdateCatalogRequestType? Type { get; set; }

    [JsonPropertyName("tracking")]
    public ItemsUpdateCatalogRequestTracking? Tracking { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("code")]
    public string? Code { get; set; }

    [JsonPropertyName("barcode")]
    public string? Barcode { get; set; }

    /// <summary>
    /// Unit of measure; without it `vnt` for a Lithuanian company and `pcs` for any other
    /// </summary>
    [JsonPropertyName("unit")]
    public string? Unit { get; set; }

    [JsonPropertyName("vatClassifierCode")]
    public string? VatClassifierCode { get; set; }

    [JsonPropertyName("vatRatePercent")]
    public string? VatRatePercent { get; set; }

    [JsonPropertyName("salePriceExclVat")]
    public string? SalePriceExclVat { get; set; }

    [JsonPropertyName("purchasePriceExclVat")]
    public string? PurchasePriceExclVat { get; set; }

    [JsonPropertyName("cnCode")]
    public string? CnCode { get; set; }

    /// <summary>
    /// CPA code of a service, six digits without dots (62.01.11 is 620111); the Italian Intrastat list of services needs it
    /// </summary>
    [JsonPropertyName("cpaCode")]
    public string? CpaCode { get; set; }

    [JsonPropertyName("originCountry")]
    public string? OriginCountry { get; set; }

    [JsonPropertyName("netMassKg")]
    public string? NetMassKg { get; set; }

    [JsonPropertyName("supplementaryUnit")]
    public string? SupplementaryUnit { get; set; }

    [JsonPropertyName("supplementaryQtyPerUnit")]
    public string? SupplementaryQtyPerUnit { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("groupId")]
    public string? GroupId { get; set; }

    [JsonPropertyName("attributes")]
    public Dictionary<string, string?>? Attributes { get; set; }

    [JsonPropertyName("documentRef")]
    public string? DocumentRef { get; set; }

    [JsonPropertyName("translations")]
    public Dictionary<
        string,
        ItemsUpdateCatalogRequestTranslationsValue?
    >? Translations { get; set; }

    [JsonPropertyName("components")]
    public IEnumerable<ItemsUpdateCatalogRequestComponentsItem>? Components { get; set; }

    [JsonPropertyName("kindId")]
    public string? KindId { get; set; }

    [JsonPropertyName("saleAccountCode")]
    public string? SaleAccountCode { get; set; }

    [JsonPropertyName("purchaseAccountCode")]
    public string? PurchaseAccountCode { get; set; }

    [JsonPropertyName("expenseAccountCode")]
    public string? ExpenseAccountCode { get; set; }

    [JsonPropertyName("manufacturer")]
    public string? Manufacturer { get; set; }

    [JsonPropertyName("grossMassKg")]
    public string? GrossMassKg { get; set; }

    [JsonPropertyName("minQuantity")]
    public string? MinQuantity { get; set; }

    [JsonPropertyName("costPrice")]
    public string? CostPrice { get; set; }

    [JsonPropertyName("isFreePrice")]
    public bool? IsFreePrice { get; set; }

    [JsonPropertyName("externalId")]
    public string? ExternalId { get; set; }

    [JsonPropertyName("isReturnable")]
    public bool? IsReturnable { get; set; }

    /// <summary>
    /// True for goods or services listed in Annex 15 to the Polish VAT Act; a sale invoice line of the item is marked P_12_Zal_15 in the KSeF FA(3) file and counts for the split payment mark (P_18A)
    /// </summary>
    [JsonPropertyName("plAnnex15")]
    public bool? PlAnnex15 { get; set; }

    [JsonPropertyName("commentRequired")]
    public bool? CommentRequired { get; set; }

    [JsonPropertyName("priceFrom")]
    public DateOnly? PriceFrom { get; set; }

    [JsonPropertyName("priceTo")]
    public DateOnly? PriceTo { get; set; }

    [JsonPropertyName("minPrice")]
    public string? MinPrice { get; set; }

    [JsonPropertyName("discountPercent")]
    public string? DiscountPercent { get; set; }

    [JsonPropertyName("maxDiscountPercent")]
    public string? MaxDiscountPercent { get; set; }

    [JsonPropertyName("loyaltyPoints")]
    public long? LoyaltyPoints { get; set; }

    [JsonPropertyName("department")]
    public string? Department { get; set; }

    [JsonPropertyName("ageRestriction")]
    public long? AgeRestriction { get; set; }

    [JsonPropertyName("packageQuantity")]
    public string? PackageQuantity { get; set; }

    [JsonPropertyName("taraCode")]
    public string? TaraCode { get; set; }

    [JsonPropertyName("certificateNumber")]
    public string? CertificateNumber { get; set; }

    [JsonPropertyName("certificateDate")]
    public DateOnly? CertificateDate { get; set; }

    [JsonPropertyName("validFrom")]
    public DateOnly? ValidFrom { get; set; }

    [JsonPropertyName("validTo")]
    public DateOnly? ValidTo { get; set; }

    [JsonPropertyName("posFlags")]
    public Dictionary<string, bool?>? PosFlags { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
