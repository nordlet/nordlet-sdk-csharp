using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record InvoicesCreateSalesResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("id")]
    public required string Id { get; set; }

    [JsonPropertyName("partnerId")]
    public required string PartnerId { get; set; }

    [JsonPropertyName("type")]
    public required InvoicesCreateSalesResponseType Type { get; set; }

    [JsonPropertyName("status")]
    public required InvoicesCreateSalesResponseStatus Status { get; set; }

    [JsonPropertyName("paymentStatus")]
    public required InvoicesCreateSalesResponsePaymentStatus PaymentStatus { get; set; }

    [JsonPropertyName("series")]
    public string? Series { get; set; }

    [JsonPropertyName("number")]
    public long? Number { get; set; }

    [JsonPropertyName("fullNumber")]
    public string? FullNumber { get; set; }

    [JsonPropertyName("issueDate")]
    public DateOnly? IssueDate { get; set; }

    [JsonPropertyName("dueDate")]
    public DateOnly? DueDate { get; set; }

    [JsonPropertyName("currency")]
    public required string Currency { get; set; }

    [JsonPropertyName("fxRate")]
    public string? FxRate { get; set; }

    [JsonPropertyName("netTotal")]
    public required string NetTotal { get; set; }

    [JsonPropertyName("vatTotal")]
    public required string VatTotal { get; set; }

    [JsonPropertyName("grossTotal")]
    public required string GrossTotal { get; set; }

    [JsonPropertyName("salesTaxPercent")]
    public string? SalesTaxPercent { get; set; }

    [JsonPropertyName("salesTaxTotal")]
    public required string SalesTaxTotal { get; set; }

    [JsonPropertyName("salesTaxJurisdiction")]
    public string? SalesTaxJurisdiction { get; set; }

    [JsonPropertyName("salesTaxExemptionId")]
    public string? SalesTaxExemptionId { get; set; }

    [JsonPropertyName("deliveryAddress")]
    public InvoicesCreateSalesResponseDeliveryAddress? DeliveryAddress { get; set; }

    [JsonPropertyName("paidAmount")]
    public required string PaidAmount { get; set; }

    /// <summary>
    /// True for an issued advance invoice whose VAT is due when it is paid, and for its credit notes: the VAT is posted and declared with each payment, not at issue
    /// </summary>
    [JsonPropertyName("advanceVatOnPayment")]
    public required bool AdvanceVatOnPayment { get; set; }

    [JsonPropertyName("journalTransactionId")]
    public string? JournalTransactionId { get; set; }

    [JsonPropertyName("reversedAt")]
    public DateTime? ReversedAt { get; set; }

    [JsonPropertyName("reversalJournalTransactionId")]
    public string? ReversalJournalTransactionId { get; set; }

    [JsonPropertyName("reversalReason")]
    public string? ReversalReason { get; set; }

    [JsonPropertyName("appliedToInvoiceId")]
    public string? AppliedToInvoiceId { get; set; }

    [JsonPropertyName("creditedInvoiceId")]
    public string? CreditedInvoiceId { get; set; }

    [JsonPropertyName("creditedInvoiceReference")]
    public string? CreditedInvoiceReference { get; set; }

    [JsonPropertyName("creditedInvoiceDate")]
    public DateOnly? CreditedInvoiceDate { get; set; }

    [JsonPropertyName("agreementId")]
    public string? AgreementId { get; set; }

    [JsonPropertyName("vatScheme")]
    public InvoicesCreateSalesResponseVatScheme? VatScheme { get; set; }

    [JsonPropertyName("intrastatTransportMode")]
    public string? IntrastatTransportMode { get; set; }

    [JsonPropertyName("intrastatDeliveryTerms")]
    public string? IntrastatDeliveryTerms { get; set; }

    [JsonPropertyName("intrastatRegion")]
    public string? IntrastatRegion { get; set; }

    [JsonPropertyName("intrastatNatureOfTransaction")]
    public string? IntrastatNatureOfTransaction { get; set; }

    [JsonPropertyName("vatCountryCode")]
    public string? VatCountryCode { get; set; }

    [JsonPropertyName("deemedSupplier")]
    public required bool DeemedSupplier { get; set; }

    [JsonPropertyName("notes")]
    public string? Notes { get; set; }

    [JsonPropertyName("documentRef")]
    public string? DocumentRef { get; set; }

    [JsonPropertyName("operationTypeId")]
    public string? OperationTypeId { get; set; }

    [JsonPropertyName("documentSeriesId")]
    public string? DocumentSeriesId { get; set; }

    [JsonPropertyName("seriesLabel")]
    public string? SeriesLabel { get; set; }

    [JsonPropertyName("discountPercent")]
    public required string DiscountPercent { get; set; }

    [JsonPropertyName("orderNumber")]
    public string? OrderNumber { get; set; }

    /// <summary>
    /// The order or contract an advance invoice is paid for: each line with the name of the goods or services, its net value and VAT, and the VAT type or rate, in the currency of the advance invoice. The Polish KSeF FA(3) file of an advance invoice writes it as the Zamowienie element (VAT Act art. 106f ust. 1 pkt 4). Only on an advance invoice (422).
    /// </summary>
    [JsonPropertyName("advanceOrder")]
    public InvoicesCreateSalesResponseAdvanceOrder? AdvanceOrder { get; set; }

    [JsonPropertyName("issuedByName")]
    public string? IssuedByName { get; set; }

    [JsonPropertyName("issuedByTitle")]
    public string? IssuedByTitle { get; set; }

    [JsonPropertyName("receivedByName")]
    public string? ReceivedByName { get; set; }

    [JsonPropertyName("receivedByTitle")]
    public string? ReceivedByTitle { get; set; }

    [JsonPropertyName("locale")]
    public string? Locale { get; set; }

    [JsonPropertyName("recurringInvoiceId")]
    public string? RecurringInvoiceId { get; set; }

    [JsonPropertyName("lockedAt")]
    public DateTime? LockedAt { get; set; }

    [JsonPropertyName("lockedBy")]
    public string? LockedBy { get; set; }

    [JsonPropertyName("payToken")]
    public string? PayToken { get; set; }

    [JsonPropertyName("payLinkEnabled")]
    public required bool PayLinkEnabled { get; set; }

    [JsonPropertyName("debtRemindersEnabled")]
    public required bool DebtRemindersEnabled { get; set; }

    [JsonPropertyName("einvoiceSystem")]
    public string? EinvoiceSystem { get; set; }

    [JsonPropertyName("einvoiceTransport")]
    public string? EinvoiceTransport { get; set; }

    [JsonPropertyName("einvoiceMessageId")]
    public string? EinvoiceMessageId { get; set; }

    [JsonPropertyName("einvoiceNumber")]
    public string? EinvoiceNumber { get; set; }

    [JsonPropertyName("einvoiceStatus")]
    public string? EinvoiceStatus { get; set; }

    [JsonPropertyName("einvoiceDetail")]
    public string? EinvoiceDetail { get; set; }

    [JsonPropertyName("einvoiceSentAt")]
    public DateTime? EinvoiceSentAt { get; set; }

    [JsonPropertyName("einvoiceCheckedAt")]
    public DateTime? EinvoiceCheckedAt { get; set; }

    [JsonPropertyName("peppolMessageId")]
    public string? PeppolMessageId { get; set; }

    [JsonPropertyName("peppolStatus")]
    public string? PeppolStatus { get; set; }

    [JsonPropertyName("peppolDetail")]
    public string? PeppolDetail { get; set; }

    [JsonPropertyName("peppolSentAt")]
    public DateTime? PeppolSentAt { get; set; }

    [JsonPropertyName("peppolCheckedAt")]
    public DateTime? PeppolCheckedAt { get; set; }

    [JsonPropertyName("createdAt")]
    public required DateTime CreatedAt { get; set; }

    [JsonPropertyName("updatedAt")]
    public required DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Gross amount of an advance invoice applied to final invoices so far; null on other documents
    /// </summary>
    [JsonPropertyName("advanceAppliedAmount")]
    public string? AdvanceAppliedAmount { get; set; }

    [JsonPropertyName("lines")]
    public IEnumerable<InvoicesCreateSalesResponseLinesItem> Lines { get; set; } =
        new List<InvoicesCreateSalesResponseLinesItem>();

    [JsonPropertyName("vatEvidence")]
    public InvoicesCreateSalesResponseVatEvidence? VatEvidence { get; set; }

    [JsonPropertyName("warnings")]
    public IEnumerable<InvoicesCreateSalesResponseWarningsItem> Warnings { get; set; } =
        new List<InvoicesCreateSalesResponseWarningsItem>();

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
