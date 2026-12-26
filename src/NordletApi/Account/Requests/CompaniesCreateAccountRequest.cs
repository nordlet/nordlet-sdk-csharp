using global::System.Text.Json.Serialization;
using NordletApi.Core;

namespace NordletApi;

[Serializable]
public record CompaniesCreateAccountRequest
{
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    [JsonPropertyName("code")]
    public string? Code { get; set; }

    [JsonPropertyName("vatCode")]
    public string? VatCode { get; set; }

    [JsonPropertyName("smeExemptionNumber")]
    public string? SmeExemptionNumber { get; set; }

    /// <summary>
    /// Registration numbers of the company other than `code` and `vatCode`, by key: `utr` (GB, Corporation Tax Unique Taxpayer Reference (UTR), 10 digits); `taxOfficeNumber` (GB, PAYE tax office number, 3 digits); `taxOfficeReference` (GB, PAYE tax office reference, 1 to 10 letters, digits or punctuation, not starting with a space); `accountsOfficeReference` (GB, Accounts Office reference, 13 characters: 3 digits, P, a letter, 7 digits and a digit or X); `ein` (US, Employer Identification Number (EIN), 9 digits whose first two are a prefix the IRS assigns); `deBusinessLicense` (US, Delaware business license number); `deWithholdingAccount` (US, Delaware withholding account number, 9 digits, the federal EIN); `deUnemploymentAccount` (US, Delaware unemployment insurance account number); `deUnemploymentRate` (US, Delaware unemployment insurance tax rate (%), a percentage from 0 to 100 with at most 4 decimals); `deEntityFileNumber` (US, Delaware Division of Corporations file number (formed in Delaware)); `deForeignEntityFileNumber` (US, Delaware Division of Corporations file number (formed in another state))
    /// </summary>
    [JsonPropertyName("identifiers")]
    public Dictionary<string, string>? Identifiers { get; set; }

    [JsonPropertyName("isVatPayer")]
    public bool? IsVatPayer { get; set; }

    [JsonPropertyName("vatPeriod")]
    public CompaniesCreateAccountRequestVatPeriod? VatPeriod { get; set; }

    /// <summary>
    /// A month in which a VAT period ends, for VAT periods that do not follow the calendar quarters
    /// </summary>
    [JsonPropertyName("vatPeriodEndMonth")]
    public long? VatPeriodEndMonth { get; set; }

    [JsonPropertyName("fiscalYearEndMonth")]
    public long? FiscalYearEndMonth { get; set; }

    /// <summary>
    /// Day of `fiscalYearEndMonth` the fiscal year ends on; the last day of the month when omitted
    /// </summary>
    [JsonPropertyName("fiscalYearEndDay")]
    public long? FiscalYearEndDay { get; set; }

    /// <summary>
    /// For a 52-53-week fiscal year: the weekday it always ends on, 0 Sunday to 6 Saturday
    /// </summary>
    [JsonPropertyName("fiscalYearWeekday")]
    public long? FiscalYearWeekday { get; set; }

    /// <summary>
    /// With `fiscalYearWeekday`: `last` ends the year on the last such weekday of `fiscalYearEndMonth`, `nearest` on the one nearest the last day of that month
    /// </summary>
    [JsonPropertyName("fiscalYearWeekRule")]
    public CompaniesCreateAccountRequestFiscalYearWeekRule? FiscalYearWeekRule { get; set; }

    [JsonPropertyName("timeZone")]
    public string? TimeZone { get; set; }

    [JsonPropertyName("filingOptions")]
    public Dictionary<string, string>? FilingOptions { get; set; }

    [JsonPropertyName("address")]
    public CompaniesCreateAccountRequestAddress? Address { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("phone")]
    public string? Phone { get; set; }

    [JsonPropertyName("iban")]
    public string? Iban { get; set; }

    [JsonPropertyName("bankName")]
    public string? BankName { get; set; }

    [JsonPropertyName("bankBic")]
    public string? BankBic { get; set; }

    /// <summary>
    /// Sort code, routing number, BSB, IFSC or institution number
    /// </summary>
    [JsonPropertyName("bankCode")]
    public string? BankCode { get; set; }

    /// <summary>
    /// Transit number (Canada)
    /// </summary>
    [JsonPropertyName("bankBranchCode")]
    public string? BankBranchCode { get; set; }

    [JsonPropertyName("bankAccountNumber")]
    public string? BankAccountNumber { get; set; }

    /// <summary>
    /// Prefix of the numbers of invoices issued without a document series; SF when not set
    /// </summary>
    [JsonPropertyName("invoicePrefix")]
    public string? InvoicePrefix { get; set; }

    /// <summary>
    /// Language a new invoice starts with when neither the invoice nor its partner names one
    /// </summary>
    [JsonPropertyName("defaultInvoiceLocale")]
    public CompaniesCreateAccountRequestDefaultInvoiceLocale? DefaultInvoiceLocale { get; set; }

    /// <summary>
    /// Note a new invoice, proforma or advance invoice starts with when it names no notes
    /// </summary>
    [JsonPropertyName("defaultInvoiceNote")]
    public string? DefaultInvoiceNote { get; set; }

    [JsonPropertyName("peppolId")]
    public string? PeppolId { get; set; }

    [JsonPropertyName("sepaCreditorId")]
    public string? SepaCreditorId { get; set; }

    [JsonPropertyName("defaultInvoiceCurrency")]
    public string? DefaultInvoiceCurrency { get; set; }

    [JsonPropertyName("legalForm")]
    public string? LegalForm { get; set; }

    [JsonPropertyName("registryName")]
    public string? RegistryName { get; set; }

    [JsonPropertyName("incorporatedOn")]
    public DateOnly? IncorporatedOn { get; set; }

    [JsonPropertyName("shareCapital")]
    public string? ShareCapital { get; set; }

    [JsonPropertyName("accountsKeptBy")]
    public CompaniesCreateAccountRequestAccountsKeptBy? AccountsKeptBy { get; set; }

    [JsonPropertyName("bookkeeperName")]
    public string? BookkeeperName { get; set; }

    [JsonPropertyName("auditorName")]
    public string? AuditorName { get; set; }

    [JsonPropertyName("auditorRegistrationNumber")]
    public string? AuditorRegistrationNumber { get; set; }

    [JsonPropertyName("auditRequired")]
    public bool? AuditRequired { get; set; }

    /// <summary>
    /// Jurisdiction the company is registered in (immutable after creation)
    /// </summary>
    [JsonPropertyName("countryCode")]
    public CompaniesCreateAccountRequestCountryCode? CountryCode { get; set; }

    /// <summary>
    /// Currency the ledger is kept in; defaults to the national currency of countryCode (immutable after creation)
    /// </summary>
    [JsonPropertyName("baseCurrency")]
    public string? BaseCurrency { get; set; }

    /// <summary>
    /// Sandbox companies hold test data and are purged immediately on delete; `companies/convert-to-live` turns one into a live company
    /// </summary>
    [JsonPropertyName("isSandbox")]
    public bool? IsSandbox { get; set; }

    /// <summary>
    /// When `isSandbox` is true, preload one sample customer, one consulting service item and one draft invoice so the sandbox is ready to explore immediately
    /// </summary>
    [JsonPropertyName("seedSampleData")]
    public bool? SeedSampleData { get; set; }

    /// <summary>
    /// The company determines its profit on a cash basis (receipts and payments, in Germany the Einnahmenüberschussrechnung of § 4 Abs. 3 EStG); it gets the cash-basis returns in its filing calendar (immutable after creation)
    /// </summary>
    [JsonPropertyName("cashBasis")]
    public bool? CashBasis { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
