namespace NordletApi;

public partial interface IDeclarationsClient
{
    /// <summary>
    /// Builds the Lithuanian Intrastat report of a month for one flow as the IDAIS INTRASTATReportSubmission XML: dispatches from the issued sale invoices and purchase credit notes, arrivals from the registered purchase invoices and sale credit notes, grouped into report items. `transactionNature`, `deliveryTerms`, `transportMode` and `regionCode` are the defaults for lines without their own values; `statisticalValueRequired` adds the statistical value to each item. Answers 422 when the company is not a VAT payer. With `persist`, the file is stored and a submission for `lt-intrastat-arrivals` or `lt-intrastat-dispatches` is created.
    /// </summary>
    WithRawResponseTask<LtIntrastatComputeDeclarationsResponse> LtIntrastatComputeAsync(
        LtIntrastatComputeDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Builds the i.VAZ transport document message (iVAZ1.3.3) for up to 100 issued waybills and returns the XML. Answers 422 when the registration code of the company is not numeric or when a waybill is not issued. With `persist`, the file is stored and a submission for `lt-ivaz` is created.
    /// </summary>
    WithRawResponseTask<LtIvazGenerateDeclarationsResponse> LtIvazGenerateAsync(
        LtIvazGenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Checks the Intrastat reporting obligation of a year per flow: the value of goods traded with other Member States in the previous year, the month from which reporting is due (January when that value already passed the reporting threshold, else the month the cumulative value of the year passes it), whether the statistical value is required, and the monthly values. Answers 422 when no thresholds are stored for the year.
    /// </summary>
    WithRawResponseTask<LtIntrastatObligationDeclarationsResponse> LtIntrastatObligationAsync(
        LtIntrastatObligationDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Builds the Lithuanian i.SAF register XML of a month: `dataType` F covers both registers, S the issued sale invoices only, P the registered purchase invoices only. Returns the XML without storing it; `declarations/submissions/create` stores it as a submission.
    /// </summary>
    WithRawResponseTask<LtIsafGenerateDeclarationsResponse> LtIsafGenerateAsync(
        LtIsafGenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Computes the fields of the Lithuanian VAT return FR0600 for the period of `months` months starting in `month`, with the breakdown by VAT classifier behind them. `deductionPercent` is the share of input VAT deducted and is written to field 28.
    /// </summary>
    WithRawResponseTask<LtFr0600ComputeDeclarationsResponse> LtFr0600ComputeAsync(
        LtFr0600ComputeDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Computes fields 5 to 7 of the monthly GPM313 from the payroll run of the month the pay was earned: the run of the previous month with `payoutTiming` `next-month`, the run of the same month with `same-month`. `paymentDay` decides whether the withheld tax goes to field 6 (paid by the 15th) or field 7 (after it). Fields 8 to 12 are returned as zero.
    /// </summary>
    WithRawResponseTask<LtGpm313ComputeDeclarationsResponse> LtGpm313ComputeAsync(
        LtGpm313ComputeDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Computes the monthly SAM figures from the payroll run of the month: per employee the insured income, the employee and employer contributions together and the resulting tariff, plus the insured count and the totals. A missing run or a run still in draft is reported in the warnings.
    /// </summary>
    WithRawResponseTask<LtSamComputeDeclarationsResponse> LtSamComputeAsync(
        LtSamComputeDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Lists the rows of the 1-SD (employment contracts that start in the date range) or of the 2-SD (contracts that ended in the range, with the final insured income and contributions from the payroll line of the termination month). Answers 422 when `fromDate` is after `toDate`.
    /// </summary>
    WithRawResponseTask<LtSdGenerateDeclarationsResponse> LtSdGenerateAsync(
        LtSdGenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Builds the Lithuanian SAF-T (version 2.01) XML for a date range: `dataType` F is the full file, GL, SI, PI, PA, MG and AS limit it to the general ledger, sale invoices, purchase invoices, payments, movements of goods or asset transactions. Answers 422 when `fromDate` is after `toDate`. With `persist`, the file is stored and a submission for `lt-saft` is created.
    /// </summary>
    WithRawResponseTask<LtSaftGenerateDeclarationsResponse> LtSaftGenerateAsync(
        LtSaftGenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Builds an i.VAZ amendment message for up to 100 issued waybills as TransportDocumentAmendment elements. `corrections` carries corrected values per waybill: `consigneePartnerId`, `unloadAddress`, `vehiclePlate`, `trailerPlate`, `driverName`, `driverSurname` (the last three can be cleared with null) and line `quantity` by line id; the message carries the waybill with them applied, and with `persist` they are also stored on the waybill. Answers 422 when the registration code of the company is not numeric, when a waybill is not issued, or when a correction names a waybill not in `waybillIds`, a waybill twice, a line not on its waybill or a consignee partner the company does not have. With `persist`, the file is stored and a submission for `lt-ivaz-amendment` is created.
    /// </summary>
    WithRawResponseTask<LtIvazAmendDeclarationsResponse> LtIvazAmendAsync(
        LtIvazAmendDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Builds an i.VAZ cancellation message for up to 100 waybills, each with a cancellation reason code and optional additional information. Answers 422 when the registration code of the company is not numeric; a waybill that was never issued is reported in the warnings. With `persist`, the file is stored and a submission for `lt-ivaz-cancellation` is created.
    /// </summary>
    WithRawResponseTask<LtIvazCancelDeclarationsResponse> LtIvazCancelAsync(
        LtIvazCancelDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Computes the rows of the Lithuanian FR0564 report of a month from the issued sale invoices and credit notes with the `intra_eu_b2b` or `reverse_charge` scheme: one row per buyer VAT number of another Member State, with goods and services split by the type of the catalogue item. Invoices not in EUR and buyers without a valid EU VAT number are left out and named in the warnings; the triangular column is always zero.
    /// </summary>
    WithRawResponseTask<LtFr0564ComputeDeclarationsResponse> LtFr0564ComputeAsync(
        LtFr0564ComputeDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Computes the rows of the annual GPM312 from the payroll runs of the payout months of the year (December of the previous year to November with `payoutTiming` `next-month`, January to December with `same-month`): one row per employee and payment type code, with the amount paid, the tax withheld and the rate applied.
    /// </summary>
    WithRawResponseTask<LtGpm312ComputeDeclarationsResponse> LtGpm312ComputeAsync(
        LtGpm312ComputeDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Computes the boxes of the Lithuanian annual corporate income tax return PLN204 for the fiscal year from the financial statements and the tax adjustments recorded with `declarations/tax-adjustments/create`: the PLN204S annex from the `non_deductible` adjustments and the PLN204Z annex from the `non_taxable_income` ones, by their `code`. The small-entity rate is applied when the size criteria allow it. Answers 422 when such an adjustment has no code or a code the annex does not list, or when no rate table covers the period.
    /// </summary>
    WithRawResponseTask<LtPln204ComputeDeclarationsResponse> LtPln204ComputeAsync(
        LtPln204ComputeDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Computes the Union OSS return of a quarter from the issued invoices and credit notes with the `oss_union` VAT scheme: one row per Member State of consumption and VAT rate, classified as standard or reduced, and a corrections section for the credit notes that credit invoices of earlier periods. Amounts are in EUR, converted at the official rate of the last day of the period. Answers 422 when the company is not established in the EU.
    /// </summary>
    WithRawResponseTask<EuOssComputeDeclarationsResponse> EuOssComputeAsync(
        EuOssComputeDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Computes the non-Union OSS return of a quarter (Directive 2006/112/EC art. 358a to 369k) from the issued invoices and credit notes with the `oss_non_union` VAT scheme: services to consumers in the EU by a company established outside it. The rows, corrections and EUR conversion are those of `declarations/eu/oss/compute` (art. 365: per Member State of consumption the value without VAT and the VAT per rate; amendments of an earlier return in a later one within three years; art. 366: euro at the rate of the last day of the period). `memberStateOfIdentification` is the Member State the company registered with for the scheme (art. 358a(2)). Answers 422 when the company is established in the EU.
    /// </summary>
    WithRawResponseTask<EuOssNonUnionComputeDeclarationsResponse> EuOssNonUnionComputeAsync(
        EuOssNonUnionComputeDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Computes the IOSS return of a month from the issued invoices and credit notes with the `ioss` VAT scheme, with the same rows, corrections and EUR conversion as `declarations/eu/oss/compute`. Answers 422 when the company is not established in the EU.
    /// </summary>
    WithRawResponseTask<EuIossComputeDeclarationsResponse> EuIossComputeAsync(
        EuIossComputeDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Builds the monthly return of the special scheme for transfers of own goods from the warehouse transfers between warehouses in two different EU Member States: one row per destination and dispatch country with the cost of the goods as the taxable amount in EUR, the transfers behind the rows, and the due date. Answers 422 when the company is not established in the EU.
    /// </summary>
    WithRawResponseTask<EuOwnGoodsTransfersComputeDeclarationsResponse> EuOwnGoodsTransfersComputeAsync(
        EuOwnGoodsTransfersComputeDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Lists the transactions of a date range that fall under EU digital reporting: issued sale invoices and credit notes with the `intra_eu_b2b` or `reverse_charge` scheme to EU customers, and registered purchase invoices from suppliers in other Member States whose lines carry a self-assessed VAT classifier. Each transaction names the article it is reported under, the Member State it is reported to, its deadline and the data still missing. Answers 422 when the company is not identified for VAT in the EU.
    /// </summary>
    WithRawResponseTask<EuDigitalReportingListDeclarationsResponse> EuDigitalReportingListAsync(
        EuDigitalReportingListDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Which platform sellers are reportable for the year (Council Directive (EU) 2021/514, Annex V; for a UK company, the HMRC digital platform reporting rules and the jurisdictions HMRC lists as reportable for the year) and why the others are excluded, the data still missing, and how the company files the report in its Member State or with HMRC.
    /// </summary>
    WithRawResponseTask<EuDac7PreviewDeclarationsResponse> EuDac7PreviewAsync(
        EuDac7PreviewDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Builds the DAC7 (DPI) XML report of a year for the Member State of the company, or the HMRC digital platform report (OECD DPI XML 1.0, file name equal to the MessageRefId) for a UK company, and returns it base64-encoded with the file name the administration expects. Answers 422 when no DAC7 filing channel exists for the company country. The sellers and the missing data behind it come from `declarations/eu/dac7/preview`.
    /// </summary>
    WithRawResponseTask<EuDac7XmlDeclarationsResponse> EuDac7XmlAsync(
        EuDac7XmlDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sums the cross-border sales to EU consumers (invoices under the `oss_union` scheme, and domestic-scheme invoices to partners without a VAT number in another Member State) of the current and the preceding calendar year as of `date` (default: the current date of the company) and compares both with the EUR 10 000 distance sales threshold.
    /// </summary>
    WithRawResponseTask<EuDistanceSalesThresholdGetDeclarationsResponse> EuDistanceSalesThresholdGetAsync(
        EuDistanceSalesThresholdGetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sums the turnover of the company within the Union (issued invoices and credit notes other than export and out-of-scope supplies) for the current and the previous calendar year as of `date` (default: the current date of the company) and compares it with the EUR 100 000 cap of the cross-border SME scheme. The status is `not_applicable` for a registered VAT payer, otherwise `below`, `approaching` or `exceeded`.
    /// </summary>
    WithRawResponseTask<EuUnionTurnoverGetDeclarationsResponse> EuUnionTurnoverGetAsync(
        EuUnionTurnoverGetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Builds the quarterly report of the cross-border SME scheme: the value of the issued supplies within the Union per Member State of supply (the VAT country of the invoice, else the country of the partner, else the home country), in the base currency of the company. Supplies that resolve to a non-EU country are left out and named in the warnings.
    /// </summary>
    WithRawResponseTask<EuSmeCrossBorderReportComputeDeclarationsResponse> EuSmeCrossBorderReportComputeAsync(
        EuSmeCrossBorderReportComputeDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns the stored table of national SME VAT exemption thresholds per Member State, with sector thresholds and intra-EU acquisition triggers where recorded, and the national and Union-wide caps of the directive. No company data is read.
    /// </summary>
    WithRawResponseTask<EuSmeThresholdsListDeclarationsResponse> EuSmeThresholdsListAsync(
        EuSmeThresholdsListDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Compares the gross turnover of the company in the current calendar year as of `date` (default: the current date of the company) with the national SME exemption threshold of its country. The status is `not_applicable` for a registered VAT payer, `unknown` when no threshold is on file or its currency differs from the base currency, otherwise `below`, `approaching` or `exceeded`; when the country has an intra-EU acquisitions trigger, the acquisitions from and services to other Member States are compared with it too.
    /// </summary>
    WithRawResponseTask<EuSmeThresholdGetDeclarationsResponse> EuSmeThresholdGetAsync(
        EuSmeThresholdGetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Lists the national VAT return forms Nordlet can compute, with the country, form key, form name, filing frequency and source.
    /// </summary>
    WithRawResponseTask<EuVatReturnPacksListDeclarationsResponse> EuVatReturnPacksListAsync(
        EuVatReturnPacksListDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Computes the national VAT return of `countryCode` for the period of `months` months starting in `month`, as the numbered boxes of the form with labels and amounts. Answers 422 when no return pack is registered for the country; the packs are listed by `declarations/eu/vat-return/packs/list`.
    /// </summary>
    WithRawResponseTask<EuVatReturnComputeDeclarationsResponse> EuVatReturnComputeAsync(
        EuVatReturnComputeDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Generate the Polish JPK_V7M(3) file (VAT declaration with evidence) for a month, per the MF schema in force since February 2026. Amounts must already be in PLN; a row carries the KSeF number stored on its invoice (NrKSeF) and is marked BFK when the invoice has none. Review the warnings before submitting via e-dokumenty.mf.gov.pl.
    /// </summary>
    WithRawResponseTask<PlJpkV7MGenerateDeclarationsResponse> PlJpkV7MGenerateAsync(
        PlJpkV7MGenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Build the rows of the Polish recapitulative statement VAT-UE for a month: section C intra-Community supplies of goods, section D intra-Community acquisitions, section E services taxed where the customer is established. Amounts are full złoty per counterparty. The VAT-UE(5) file itself goes out from the EU sales list deadline in the calendar.
    /// </summary>
    WithRawResponseTask<PlVatUeGenerateDeclarationsResponse> PlVatUeGenerateAsync(
        PlVatUeGenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Build the rows of the Polish INTRASTAT declaration for a month, arrivals or dispatches, grouped by CN code, partner country, country of origin, partner VAT number, nature of transaction, transport and delivery terms. Values are whole złoty converted at the invoice rate; credit notes with goods lines are returns (code 21). Answers 422 naming the lines when an intra-EU goods line has no CN code: a product item without an eight-digit `cnCode`, or a line without a product item whose VAT type is an intra-EU supply or acquisition of goods; lines of a triangular trade in which the company is the intermediary are left out. The IST message itself goes out from the Intrastat deadline in the calendar.
    /// </summary>
    WithRawResponseTask<PlIntrastatGenerateDeclarationsResponse> PlIntrastatGenerateAsync(
        PlIntrastatGenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List the invoices KSeF holds for this company as the buyer, for a window of acquisition timestamps. Each row carries the KSeF number and, when the document number matches a registered purchase invoice, the invoice it belongs to.
    /// </summary>
    WithRawResponseTask<PlKsefReceivedListDeclarationsResponse> PlKsefReceivedListAsync(
        PlKsefReceivedListDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Read one invoice out of KSeF by its national number. With a purchase invoice given, the KSeF number is written onto that invoice, which is what makes the purchase row of JPK_V7M carry NrKSeF instead of the BFK marker.
    /// </summary>
    WithRawResponseTask<PlKsefReceivedFetchDeclarationsResponse> PlKsefReceivedFetchAsync(
        PlKsefReceivedFetchDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Run one step of the download of the invoices KSeF holds for this company as the buyer: a finished export package is read and each invoice in it is stored as a capture (`capture/documents/list`, provider `ksef`) with its draft and the matched supplier, or its KSeF number is written onto the registered purchase invoice of the same supplier and document number; then the next export is started from where the last one ended. `state` is `started` or `pending` while KSeF builds the package (call again later) and `done` when a package was read. The same step runs on a schedule for every company whose KSeF settings use the direct transport. The first run starts at the moment it runs; `from` starts the download at an earlier moment, at most 100 days back. Emits `document_capture.ksef_received` for each stored invoice. Answers 422 when KSeF is not set up with the direct transport.
    /// </summary>
    WithRawResponseTask<PlKsefReceivedSyncDeclarationsResponse> PlKsefReceivedSyncAsync(
        PlKsefReceivedSyncDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The UPO for a KSeF session. KSeF issues one receipt per session rather than per invoice, so the session reference number from the send is what identifies it.
    /// </summary>
    WithRawResponseTask<PlKsefReceiptDeclarationsResponse> PlKsefReceiptAsync(
        PlKsefReceiptDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The differences between the accounting result and the taxable profit: non-deductible expenses, income added to or left out of the tax base, extra deductible expenses, donations, losses carried forward, reliefs and tax credits. The annual corporate income tax return is built from them.
    /// </summary>
    WithRawResponseTask<TaxAdjustmentsListDeclarationsResponse> TaxAdjustmentsListAsync(
        TaxAdjustmentsListDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Records a tax adjustment of one kind for a tax year, with an optional form `code`. Answers 422 when the amount is zero.
    /// </summary>
    WithRawResponseTask<TaxAdjustmentsCreateDeclarationsResponse> TaxAdjustmentsCreateAsync(
        TaxAdjustmentsCreateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Changes the kind, code, amount or description of a recorded tax adjustment; fields left out keep their value and an empty `code` clears it. Answers 422 when the new amount is zero.
    /// </summary>
    WithRawResponseTask<TaxAdjustmentsUpdateDeclarationsResponse> TaxAdjustmentsUpdateAsync(
        TaxAdjustmentsUpdateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Deletes a recorded tax adjustment.
    /// </summary>
    WithRawResponseTask<TaxAdjustmentsDeleteDeclarationsResponse> TaxAdjustmentsDeleteAsync(
        TaxAdjustmentsDeleteDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// What the company has paid the administration towards a tax before the return is filed: payments on account, tax withheld at source by others, a final settlement, and a refund received. Returns report these on their own lines, so the amount they ask for is the balance.
    /// </summary>
    WithRawResponseTask<TaxPaymentsListDeclarationsResponse> TaxPaymentsListAsync(
        TaxPaymentsListDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Records a payment made towards a tax (`tax`) of a year, and of a month when given, as an advance payment, tax withheld by others, a final settlement or a refund received. Answers 422 when the amount is zero.
    /// </summary>
    WithRawResponseTask<TaxPaymentsCreateDeclarationsResponse> TaxPaymentsCreateAsync(
        TaxPaymentsCreateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Changes the kind, amount, payment date, reference or description of a recorded tax payment; fields left out keep their value and an empty `reference` clears it. Answers 422 when the new amount is zero, and 409 when the kind or amount of a payment booked from a bank transaction (`bank/transactions/post`) changes.
    /// </summary>
    WithRawResponseTask<TaxPaymentsUpdateDeclarationsResponse> TaxPaymentsUpdateAsync(
        TaxPaymentsUpdateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Deletes a recorded tax payment. Answers 409 when the payment is booked from a bank transaction (`bank/transactions/post`).
    /// </summary>
    WithRawResponseTask<TaxPaymentsDeleteDeclarationsResponse> TaxPaymentsDeleteAsync(
        TaxPaymentsDeleteDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sets the provisional pro-rata percentage of the company for a calendar year (`fiscalYear`). Purchase lines on a VAT type marked pro-rata (`prorata`) deduct that share of their VAT, book the rest into the line's expense, and the VAT returns declare only the deductible part. Without a percentage for the year such a line deducts 100 % and `purchases/invoices/register` answers the warning `prorata_not_set`. Setting it again replaces the percentage for documents registered afterwards; documents already registered are not changed. The year-end adjustment to the definitive pro-rata is `declarations/vat-prorata/adjustment/get` and `post`.
    /// </summary>
    WithRawResponseTask<VatProrataSetDeclarationsResponse> VatProrataSetAsync(
        VatProrataSetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Answers the percentage set with `declarations/vat-prorata/set` for the fiscal year; 404 when none is set.
    /// </summary>
    WithRawResponseTask<VatProrataGetDeclarationsResponse> VatProrataGetAsync(
        VatProrataGetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Computes the definitive pro-rata of a calendar year and the adjustment of the VAT deducted at the provisional pro-rata (Codul fiscal art. 300 alin. (8), (12) and (14)), for a Romanian company. `computedPercent` is the supplies of the year with the right of deduction (D300 rows 1, 3, 9-11, 13, 14, 16-18 and the regularisations) over those plus the supplies without it (row 15), net of credit notes and of the sale invoices of disposed fixed assets (alin. (7) lit. a)), rounded up to the next whole percent. `definitivePercent` in the body replaces it, for the exclusions Nordlet does not detect or a special pro-rata (alin. (16)). `proRataVat` is the VAT of the year's purchase lines on pro-rata VAT types before the pro-rata, `deductedVat` what the VAT returns deducted at the provisional percentage, `adjustment` the definitive deductible VAT less `deductedVat` (positive: more VAT to deduct). 422 for a company outside Romania.
    /// </summary>
    WithRawResponseTask<VatProrataAdjustmentGetDeclarationsResponse> VatProrataAdjustmentGetAsync(
        VatProrataAdjustmentGetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Posts the `adjustment` of `declarations/vat-prorata/adjustment/get` as a journal transaction (`documentType` `vat_prorata_adjustment`, `documentId` the year) dated 31 December: a positive adjustment debits the `purchases.vatReceivable` posting rule account and credits `accountCode`, a negative one the other way round. The D300 of the period that contains 31 December declares it in row 34 (`R31_2`, Ajustări conform pro-rata), as Codul fiscal art. 300 alin. (14) lit. b) and the OPANAF 174/2026 instructions say. 422 when there is no adjustment or it is zero, for a company outside Romania and for an account that is missing or not postable; 409 when the period is locked and when the year already has an adjustment that is not reversed (reverse it with `ledger/journal/transactions/reverse`).
    /// </summary>
    WithRawResponseTask<VatProrataAdjustmentPostDeclarationsResponse> VatProrataAdjustmentPostAsync(
        VatProrataAdjustmentPostDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Lists the percentages set with `declarations/vat-prorata/set`, oldest fiscal year first.
    /// </summary>
    WithRawResponseTask<VatProrataListDeclarationsResponse> VatProrataListAsync(
        VatProrataListDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Whether the general meeting adopted the annual accounts and on which date, the date the accounts were prepared, and which directors signed them. The annual accounts filed with the trade register are built from these facts.
    /// </summary>
    WithRawResponseTask<AnnualAccountsGetDeclarationsResponse> AnnualAccountsGetAsync(
        AnnualAccountsGetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Creates or replaces the record of a year: whether and when the accounts were adopted, when they were prepared, whether they were audited (with the qualification flag and the auditor report date) or the auditor was not elected, the report texts and the appropriation of the result. Answers 422 when `adopted` is true without `adoptionDate`, when the adoption date is not after 31 December of the year, or when the date of preparation is after the adoption date.
    /// </summary>
    WithRawResponseTask<AnnualAccountsSetDeclarationsResponse> AnnualAccountsSetAsync(
        AnnualAccountsSetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Adds a director to the signatures of the annual accounts of the year: signed, with the date and place of signature, or not signed, with the reason. Answers 422 when no annual accounts record exists for the year (`declarations/annual-accounts/set` first), when a signed entry lacks the date or the place, or when an unsigned entry lacks the reason.
    /// </summary>
    WithRawResponseTask<AnnualAccountsSignaturesCreateDeclarationsResponse> AnnualAccountsSignaturesCreateAsync(
        AnnualAccountsSignaturesCreateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Replaces the name, type and signing facts of a recorded director signature. Answers 422 when a signed entry lacks the date or the place of signature, or when an unsigned entry lacks the reason.
    /// </summary>
    WithRawResponseTask<AnnualAccountsSignaturesUpdateDeclarationsResponse> AnnualAccountsSignaturesUpdateAsync(
        AnnualAccountsSignaturesUpdateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Deletes a recorded director signature.
    /// </summary>
    WithRawResponseTask<AnnualAccountsSignaturesDeleteDeclarationsResponse> AnnualAccountsSignaturesDeleteAsync(
        AnnualAccountsSignaturesDeleteDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Adds a profit distribution decision (decision date, kind, amount, description) to the annual accounts record of the year. Answers 422 when no annual accounts record exists for the year.
    /// </summary>
    WithRawResponseTask<AnnualAccountsDistributionsCreateDeclarationsResponse> AnnualAccountsDistributionsCreateAsync(
        AnnualAccountsDistributionsCreateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Replaces the decision date, kind, amount and description of a recorded profit distribution.
    /// </summary>
    WithRawResponseTask<AnnualAccountsDistributionsUpdateDeclarationsResponse> AnnualAccountsDistributionsUpdateAsync(
        AnnualAccountsDistributionsUpdateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Deletes a recorded profit distribution.
    /// </summary>
    WithRawResponseTask<AnnualAccountsDistributionsDeleteDeclarationsResponse> AnnualAccountsDistributionsDeleteAsync(
        AnnualAccountsDistributionsDeleteDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Links a file uploaded through files/upload (its storageKey) to the annual accounts of the year as the notes, the management report, the auditor statement, the profit appropriation resolution, the approval certificate, the general data sheet, the full report as a pdf, or another document. Deposits that must carry these documents take them from here.
    /// </summary>
    WithRawResponseTask<AnnualAccountsAttachmentsAddDeclarationsResponse> AnnualAccountsAttachmentsAddAsync(
        AnnualAccountsAttachmentsAddDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Removes the attachment from the annual accounts and deletes its file record and the stored bytes.
    /// </summary>
    WithRawResponseTask<AnnualAccountsAttachmentsDeleteDeclarationsResponse> AnnualAccountsAttachmentsDeleteAsync(
        AnnualAccountsAttachmentsDeleteDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Compute the company income tax return TD4 of a tax year from the ledger and the recorded tax adjustments: the accounting profit, the add-backs, deductions, capital allowances and losses brought forward, the chargeable income, the corporation tax at the rate of the year and the double tax relief, as the fields the company keys into TAXISnet or Tax For All. The Tax Department publishes no upload layout for the TD4; the XML is a working file.
    /// </summary>
    WithRawResponseTask<CyTd4GenerateDeclarationsResponse> CyTd4GenerateAsync(
        CyTd4GenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Build the annual return HE32 of a year: the figures the Registrar’s e-filing screens ask for (company number, registered office, made-up-to date, share capital, register of members, directors and secretary, annual general meeting date, the accounts summary), the working file, and the printed form HE32(I) filled in as a PDF for signing and for keying into the Registrar’s system, which takes the return only through its own screens.
    /// </summary>
    WithRawResponseTask<CyHe32GenerateDeclarationsResponse> CyHe32GenerateAsync(
        CyHe32GenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Build one of the German returns that ELSTER accepts only through a licensed ERiC transmission (E-Bilanz, Körperschaftsteuer, Gewerbesteuer with its Zerlegungserklärung, annual VAT return, Lohnsteuer-Anmeldung, Lohnsteuerbescheinigung) for the company to send through its own ELSTER-capable program, or the Anlage EÜR with the Anlage AVEÜR of a cash-basis company as a UTF-8 CSV file of its Zeilen and Kennzahlen (`de-euer`, 422 for a company without the cash-basis flag). The period is the year, or YYYY-MM for the monthly Lohnsteuer-Anmeldung.
    /// </summary>
    WithRawResponseTask<DeReturnsGenerateDeclarationsResponse> DeReturnsGenerateAsync(
        DeReturnsGenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The Anlage EÜR and the Anlage AVEÜR of a year for a company that determines its profit on a cash basis (§ 4 Abs. 3 EStG), as the Zeilen and Kennzahlen of the official 2025 forms with their amounts: the receipts and payments of the year from the invoice payments (each payment split over the lines of its invoice), the payroll and tax payments and the journal transactions on cash and bank accounts, and the asset register for the Anlage AVEÜR and the AfA. Accounts are placed on the Zeilen through the de-euer statement scheme (ledger/statement-rows/set). Refused with 422 for a company without the cash-basis flag.
    /// </summary>
    WithRawResponseTask<DeEuerGetDeclarationsResponse> DeEuerGetAsync(
        DeEuerGetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The facts of one year that the German annual returns (Körperschaftsteuer, Gewerbesteuer, Umsatzsteuererklärung) need and the ledger does not hold: changes of shareholders, contracts with shareholders, the tax contribution account, loss carry-back, the donation carry-forward, the business premises with the municipalities for the apportionment of the trade tax, the land values or property tax and the participations for the trade tax additions and reductions, the foreign income per country for the Anlage AESt, the date of leaving the small-business scheme, the Anlage UN answers of a company seated abroad and, for a cash-basis company, the kind of income and the withdrawals and contributions of the owner for the Anlage EÜR. A key that is absent has not been answered.
    /// </summary>
    WithRawResponseTask<DeReturnFactsGetDeclarationsResponse> DeReturnFactsGetAsync(
        DeReturnFactsGetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Replace the facts of one year for the German annual returns. The returns built afterwards read them; a key left out stays unanswered.
    /// </summary>
    WithRawResponseTask<DeReturnFactsSetDeclarationsResponse> DeReturnFactsSetAsync(
        DeReturnFactsSetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Build the DEÜV notifications of a month (Anmeldung for every start, Abmeldung for every leaving, in December the Jahresmeldung for everyone employed on 31 December) as DSME records with the DBME, DBNA, DBGB and DBAN blocks of Anlage 4 in force from 2026, from the approved payroll runs and the employee record, for the company's own transmission channel.
    /// </summary>
    WithRawResponseTask<DeDeuevGenerateDeclarationsResponse> DeDeuevGenerateAsync(
        DeDeuevGenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Build the monthly contribution statement to the health insurers (Beitragsnachweis) from the payroll run: one fixed-length record BW02 per insurer, in the record layout in force from 2026, ready for the company's own transmission channel.
    /// </summary>
    WithRawResponseTask<DeBeitragsnachweisGenerateDeclarationsResponse> DeBeitragsnachweisGenerateAsync(
        DeBeitragsnachweisGenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Compute the oplysningsskema for selskaber (selskabsselvangivelsen) of an income year from the ledger and the recorded tax adjustments: accounting result before tax, tax adjustments, losses carried forward, taxable income, the 22 % corporation tax, reliefs and the balance, as the rubrikker the company keys into TastSelv Selskabsskat (DIAS). Skatteforvaltningen publishes no file format for the return; the XML is a working file.
    /// </summary>
    WithRawResponseTask<DkSelskabsskatGenerateDeclarationsResponse> DkSelskabsskatGenerateAsync(
        DkSelskabsskatGenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The figures of TSD annexes 4 (fringe benefits), 5 (gifts, donations and entertainment costs) and 6 (non-business expenses and other payments) entered for a month, and the annexes Nordlet calculates from them: the calculated codes, the income tax added to code 114 and the social tax (code 4180) added to code 115. Annex 5 sums the year: the gifts to listed persons and the entertainment costs of the earlier months, and the personalised social-taxed payments of annex 1 from the payroll runs paid in the year so far. The `ee-cit-return` file carries the annexes next to annex 7. From 2025 (rate 22/78).
    /// </summary>
    WithRawResponseTask<EeTsdAnnexesGetDeclarationsResponse> EeTsdAnnexesGetAsync(
        EeTsdAnnexesGetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Replace the figures of TSD annexes 4, 5 and 6 for a month; an annex left out is not filed that month, and a body with no annex removes the month. Amounts are the figures the form asks the company to enter; Nordlet calculates the rest (4060, 4070, 4080, 4090, 4140, 4170, 4180, 4181; 5020, 5030 or 5050, 5060 to 5090, 5110 to 5170, 5190; 6000, 6140 to 6170) and refuses (422) a month whose figures do not compute. Annex 5 part II (`listedPersonTaxableGifts`, 5180) is for a person on the TuMS § 11 lg 1 list and excludes part I.
    /// </summary>
    WithRawResponseTask<EeTsdAnnexesSetDeclarationsResponse> EeTsdAnnexesSetAsync(
        EeTsdAnnexesSetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Build, without sending, the employment register (töötamise register) entry for an employment contract: the start of work, or its end with the reason recorded on the contract, as the TOOTREG v2 XML that `employment-register/send` sends to e-MTA over X-tee.
    /// </summary>
    WithRawResponseTask<EeEmploymentRegisterGenerateDeclarationsResponse> EeEmploymentRegisterGenerateAsync(
        EeEmploymentRegisterGenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Send one employment register (töötamise register) entry for an employment contract to e-MTA over X-tee: the start of work, or its end with the reason recorded on the contract.
    /// </summary>
    WithRawResponseTask<EeEmploymentRegisterSendDeclarationsResponse> EeEmploymentRegisterSendAsync(
        EeEmploymentRegisterSendDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Nordlet's declaración responsable for its VERI*FACTU invoicing system (Orden HAC/1177/2024, art. 15), as a PDF and as plain text.
    /// </summary>
    WithRawResponseTask<EsVerifactuDeclaracionResponsableDeclarationsResponse> EsVerifactuDeclaracionResponsableAsync(
        EsVerifactuDeclaracionResponsableDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Calculates a Hungarian termination payroll settlement (Mt. 69-70. §, 77. §, 115-125. §, 136. § (3), 148-151. §): splits worked days and release-from-work-duties periods (felmentési idő) across calendar months and scheduled base-salary changes (e.g. a 1 January raise during a December-to-January notice period), adds the 6-month wage-supplement daily average, pro-rates unused annual leave for every open year and values it at the exit távolléti díj, computes statutory severance when applicable, and returns both a full tax preview on `payDate` (SZJA, TB, szocho or KIVA) and ready-to-pass `gross` + period-tagged `additions` (`periodFrom`/`periodTo`) for `payroll/runs/create` so the monthly 2608/2708 filing automatically splits 2608M-08 and 2608M-09-02 across insurance periods.
    /// </summary>
    WithRawResponseTask<HuTerminationCalculateDeclarationsResponse> HuTerminationCalculateAsync(
        HuTerminationCalculateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Builds the complete Hungarian statutory termination certificate pack (kilépő igazolások) from approved payroll runs, incapacity records, and leave balances, with optional pre-issuance overrides for non-payroll data: (1) complete numbered Foglalkoztatási igazolás (Flt. 36/A. § (2) points 1-14 including employer TEÁOR code, natural personal details, prior 4 calendar quarters TB base and fractional insured months, termination wage, absence fee, other entitlements, severance, paternity/parental leave, TB payer site declaration, and explicit &gt;30-day unpaid leave declaration), (2) NAV Adatlap (Szja tv. 46. § (5)), (3) Szabadság elszámolás (Mt. 115-125. §), (4) period-separated Járulékigazolás (Tbj.), (5) Tartozás- és letiltási igazolás (Vht. 78. §), and (6) separate Adatlap a bírósági végzéssel meghatározott tartási kötelezettségekről (Vht. 78. §). Pass `includeHtml: true` to receive a print-ready UTF-8 HTML document.
    /// </summary>
    WithRawResponseTask<HuTerminationCertificatesDeclarationsResponse> HuTerminationCertificatesAsync(
        HuTerminationCertificatesDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Previews Hungarian KIVA (kisvállalati adó, Katv., 10% rate) figures for either a quarterly advance (`YYYY-Q1`..`YYYY-Q4`) or an annual settlement (`YYYY`) before generating the `26KIVA` ÁNYK XML via `declarations/calendar/submit`.
    /// </summary>
    WithRawResponseTask<HuKivaPreviewDeclarationsResponse> HuKivaPreviewAsync(
        HuKivaPreviewDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Build the Form CT1 of an accounting year as the ROS version 26 XML and the accompanying financial statements as inline XBRL on the FRS 102 Irish Extension 2026 taxonomy Revenue accepts, both from the ledger, the recorded tax adjustments, the annual accounts record and the officers, for upload through the company’s own ROS account. Says whether the company is above the iXBRL deferral limits (balance sheet total €4.4 million, turnover €8.8 million, 50 employees).
    /// </summary>
    WithRawResponseTask<IeCt1GenerateDeclarationsResponse> IeCt1GenerateAsync(
        IeCt1GenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Build the working paper for the Form B1 annual return of a financial year - company details, registered office, directors and secretary recorded with officers/create, the members recorded with ledger/owners/create, the issued share capital and the figures of the financial statements - in the order the CORE screens ask for them. The CRO publishes no file format for the B1, so it is keyed into CORE.
    /// </summary>
    WithRawResponseTask<IeB1GenerateDeclarationsResponse> IeB1GenerateAsync(
        IeB1GenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Build the Return of Trading Details of a calendar year from the issued sale documents and the registered purchase invoices: the net value of supplies, intra-Community acquisitions, purchases for resale and purchases not for resale, in whole euro, by Irish VAT rate, in the order the ROS screen asks for them. Revenue publishes no upload format for the RTD, so the figures are keyed into ROS; `xml` is a working paper, not a file ROS accepts.
    /// </summary>
    WithRawResponseTask<IeRtdGenerateDeclarationsResponse> IeRtdGenerateAsync(
        IeRtdGenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Build the TD16-TD19 integration document for a registered purchase invoice and send it to the Sistema di Interscambio. Since July 2022 a purchase from a supplier established abroad is reported this way instead of the esterometro. The Italian VAT rate to self-assess is a judgement about the supply: pass vatRatePercent unless the purchase lines already carry it, otherwise the request is refused rather than guessed. The document type is `tipoDocumento` when given, else the one the VAT types of the lines name (TD17-*, TD18-*, TD19-*; 422 when the lines name different ones), else TD18 or TD19 for catalog products and TD17 otherwise. Lines whose VAT type is import VAT paid at customs are left out, and a purchase with only such lines is refused with 422: the customs declaration documents it (art. 77 c. 4 of the Testo unico IVA, DLgs 10/2026).
    /// </summary>
    WithRawResponseTask<ItSdiPurchaseSendDeclarationsResponse> ItSdiPurchaseSendAsync(
        ItSdiPurchaseSendDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Render the TD16-TD19 integration document for a registered purchase invoice without sending it, so the rate and the document type can be checked first. The document type and the customs lines are decided as in `declarations/it/sdi/purchase-send`.
    /// </summary>
    WithRawResponseTask<ItSdiPurchasePreviewDeclarationsResponse> ItSdiPurchasePreviewAsync(
        ItSdiPurchasePreviewDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Compute the TFR of each employee in the approved payroll run of `year` and `month`: the quota is the TFR base divided by 13.5 (art. 2120 c. 2 c.c.), less the 0.50% contribution of art. 3 L. 297/1982 on the base of the employee's INPS IVS contribution. The TFR base is the pay of the period (`retribuzione`), the tredicesima, the quattordicesima and the benefit in kind; other payment types count only when listed in `includePaymentTypes`, because art. 2120 c. 3 counts a payment only when it is not occasional and the collective agreement may say otherwise (tips and the TFR paid out are refused). `destination` is the employee option `itTfrDestinazione`: `azienda` (default, kept in the company), `fondo-tesoreria` or `previdenza-complementare`.
    /// </summary>
    WithRawResponseTask<ItTfrAccrualComputeDeclarationsResponse> ItTfrAccrualComputeAsync(
        ItTfrAccrualComputeDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Post the TFR of each employee in the approved payroll run of `year` and `month`: the quota is the TFR base divided by 13.5 (art. 2120 c. 2 c.c.), less the 0.50% contribution of art. 3 L. 297/1982 on the base of the employee's INPS IVS contribution. The TFR base is the pay of the period (`retribuzione`), the tredicesima, the quattordicesima and the benefit in kind; other payment types count only when listed in `includePaymentTypes`, because art. 2120 c. 3 counts a payment only when it is not occasional and the collective agreement may say otherwise (tips and the TFR paid out are refused). `destination` is the employee option `itTfrDestinazione`: `azienda` (default, kept in the company), `fondo-tesoreria` or `previdenza-complementare`. The journal transaction (`documentType` `it_tfr_accrual`, `documentId` YYYY-MM) is dated the last day of the month: debit `expenseAccountCode` (B9 c) with the whole accrual, credit `fundAccountCode` (liability C) with the TFR kept in the company and `payableAccountCode` (D14) with the TFR due to the Fondo di Tesoreria or a pension fund (OIC 31 §§ 60-76). 422 when there is nothing to accrue or an account the accrual needs is missing; 409 when the accounting period is locked and when the month is already posted and not reversed (reverse it with `ledger/journal/transactions/reverse`).
    /// </summary>
    WithRawResponseTask<ItTfrAccrualPostDeclarationsResponse> ItTfrAccrualPostAsync(
        ItTfrAccrualPostDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Compute the revaluation at 31 December of `year` of the TFR kept in the company (art. 2120 c. 5 c.c.): each `funds` amount is the TFR of the employee at 31 December of the previous year, without the quota of `year`, as the company keeps it; the rate is 1.5% plus 75% of the increase of the ISTAT FOI index of December (`foiDecember`) against the previous December (`foiPreviousDecember`), not rounded, and a fall of the index adds nothing. The 17% substitute tax (art. 11 c. 3 D.Lgs. 47/2000) is taken from the revaluation and paid with F24 code 1713 by 16 February; `accontoNextYear` is the acconto of the next year (code 1712, 16 December) at 17% of 90% of the revaluation. An employee who left in or before `year` is left out with a warning, because art. 2120 c. 6 revalues to the month of termination.
    /// </summary>
    WithRawResponseTask<ItTfrRevaluationComputeDeclarationsResponse> ItTfrRevaluationComputeAsync(
        ItTfrRevaluationComputeDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Post the revaluation at 31 December of `year` of the TFR kept in the company (art. 2120 c. 5 c.c.): each `funds` amount is the TFR of the employee at 31 December of the previous year, without the quota of `year`, as the company keeps it; the rate is 1.5% plus 75% of the increase of the ISTAT FOI index of December (`foiDecember`) against the previous December (`foiPreviousDecember`), not rounded, and a fall of the index adds nothing. The 17% substitute tax (art. 11 c. 3 D.Lgs. 47/2000) is taken from the revaluation and paid with F24 code 1713 by 16 February; `accontoNextYear` is the acconto of the next year (code 1712, 16 December) at 17% of 90% of the revaluation. An employee who left in or before `year` is left out with a warning, because art. 2120 c. 6 revalues to the month of termination. The journal transaction (`documentType` `it_tfr_revaluation`, `documentId` the year) is dated 31 December: debit `expenseAccountCode` (B9 c) with the revaluation, credit `fundAccountCode` (liability C) with the revaluation less the tax and `taxAccountCode` with the tax. 422 when there is nothing to revalue; 409 when the accounting period is locked and when the year is already posted and not reversed (reverse it with `ledger/journal/transactions/reverse`).
    /// </summary>
    WithRawResponseTask<ItTfrRevaluationPostDeclarationsResponse> ItTfrRevaluationPostAsync(
        ItTfrRevaluationPostDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Compute the INAIL autoliquidazione premium of the employees' policy (polizza dipendenti) due by 16 February of `year` + 1: the regolazione of `year` on the wages paid in `year` and the rata of `year` + 1. The wages are the INAIL bases of the approved Italian payroll runs paid in `year` (DPR 1124/1965 art. 28: the wages actually paid), rounded to the euro; a run without the INAIL component counts the base of its INPS IVS contribution, with a warning. Each entry of `positions` is a PAT and voce of the INAIL basi di calcolo with its `tassoRegolazione` and `tassoRata` (the tasso applicato, per mille), the reduction of the basi di calcolo in percent of the premium (`riduzioneRegolazione`, `riduzioneRata`), the partly exempt wages (`quoteEsenti`), a lower presumed wage for the rata communicated to INAIL (`retribuzioniRata`) and the employees it covers (`employeeIds`, required when there is more than one position). premium = wages x tasso / 1000, less the reduction, plus the 1% addizionale ex ANMIL; the regolazione subtracts `rataAnticipata`, the rata requested for `year` in the basi di calcolo; intermediate amounts have five decimals and the total is rounded to the cent (INAIL guide to the autoliquidazione 2025/2026). With `rateazione` the total is paid in four instalments of 25% on 16 February, 16 May, 20 August and 16 November (moved to the next working day), the last three with the interest coefficients INAIL publishes each January (recorded for 2026 only). With `codiceDitta`, `codiceDittaControlCode` and `sedeInail` the response carries the F24 INAIL row: numero di riferimento 90 followed by `year` + 1, causale P.
    /// </summary>
    WithRawResponseTask<ItInailAutoliquidazioneComputeDeclarationsResponse> ItInailAutoliquidazioneComputeAsync(
        ItInailAutoliquidazioneComputeDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Build the F24 telematic file (Agenzia delle Entrate specification for taxpayers, records A, M, V and Z) that pays instalment `instalment` (1 for the single payment) of the INAIL autoliquidazione premium of the employees' policy (polizza dipendenti) due by 16 February of `year` + 1: the regolazione of `year` on the wages paid in `year` and the rata of `year` + 1. The wages are the INAIL bases of the approved Italian payroll runs paid in `year` (DPR 1124/1965 art. 28: the wages actually paid), rounded to the euro; a run without the INAIL component counts the base of its INPS IVS contribution, with a warning. Each entry of `positions` is a PAT and voce of the INAIL basi di calcolo with its `tassoRegolazione` and `tassoRata` (the tasso applicato, per mille), the reduction of the basi di calcolo in percent of the premium (`riduzioneRegolazione`, `riduzioneRata`), the partly exempt wages (`quoteEsenti`), a lower presumed wage for the rata communicated to INAIL (`retribuzioniRata`) and the employees it covers (`employeeIds`, required when there is more than one position). premium = wages x tasso / 1000, less the reduction, plus the 1% addizionale ex ANMIL; the regolazione subtracts `rataAnticipata`, the rata requested for `year` in the basi di calcolo; intermediate amounts have five decimals and the total is rounded to the cent (INAIL guide to the autoliquidazione 2025/2026). With `rateazione` the total is paid in four instalments of 25% on 16 February, 16 May, 20 August and 16 November (moved to the next working day), the last three with the interest coefficients INAIL publishes each January (recorded for 2026 only). With `codiceDitta`, `codiceDittaControlCode` and `sedeInail` the response carries the F24 INAIL row: numero di riferimento 90 followed by `year` + 1, causale P. The file carries the INAIL row only, dated the instalment's due date; the debit account is given when the file is authenticated unless the company has exactly one active EUR account with an Italian IBAN. 422 without `codiceDitta`, when nothing is due (a credit is compensated in another F24) and for an instalment whose interest coefficients are not recorded.
    /// </summary>
    WithRawResponseTask<ItInailAutoliquidazioneF24DeclarationsResponse> ItInailAutoliquidazioneF24Async(
        ItInailAutoliquidazioneF24DeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Upload the SAF-T file to i.SAF-T over the iSAFTUploaderService web service and start its processing. The file, the case reference and the status are kept as a declaration submission (submissionId), whose outcome Nordlet then checks with i.SAF-T. The submission itself is confirmed separately, because after confirmation the file can no longer be corrected. A range and data type already sent is sent again only with amend: true.
    /// </summary>
    WithRawResponseTask<LtSaftSendDeclarationsResponse> LtSaftSendAsync(
        LtSaftSendDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Render the Sodra 1-SD or 2-SD notice for the contracts starting or ending in the range as an .ffdata document for EDAS.
    /// </summary>
    WithRawResponseTask<LtSdFfdataDeclarationsResponse> LtSdFfdataAsync(
        LtSdFfdataDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Render the annual corporate income tax return PLN204 as an .ffdata document, including the PLN204S and PLN204Z annexes, from the ledger and the tax adjustments recorded for that year.
    /// </summary>
    WithRawResponseTask<LtPln204FfdataDeclarationsResponse> LtPln204FfdataAsync(
        LtPln204FfdataDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Build the notice of employees (Ziņas par darba ņēmējiem, VID EDS document DokZDNv3) for an employment contract, for upload in EDS: the start of work with ziņu kods 11 and the employee's profession code (`lvProfesijasKods`), or the end of the contract with `endCode`, the ziņu kods 21 to 26 of annex 1 of MK noteikumi Nr. 827. Answers 422 when the start has no profession code, the end has no `endCode`, the contract has no end date or the employee's personal code is not a Latvian personas kods.
    /// </summary>
    WithRawResponseTask<LvEmployeeNoticeGenerateDeclarationsResponse> LvEmployeeNoticeGenerateAsync(
        LvEmployeeNoticeGenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The boxes of the FS7 Payer's Annual Reconciliation Statement of a year (A1 to A4, the share options question, B1, C1 to C4, D1 to D4, E1, E2 and F2) from the approved payroll runs, equal to the totals of the FS3 lodgement file of the `mt-annual-payroll-statements` deadline, with a PDF working copy that lists them. The Malta Tax and Customs Administration publishes no file for the FS7: a payer with fewer than 10 FS3s files the barcoded FS7 it issues, and the others key the figures into its FS7 web form or e-filing spreadsheet, so the figures are transcribed. `leftToPayer` names what Nordlet does not hold: the principal's name, position and signature, the Jobsplus number, the childcare question, tax arrears (PCU2(A)) and the payments of section F with F1 and F3.
    /// </summary>
    WithRawResponseTask<MtFs7GenerateDeclarationsResponse> MtFs7GenerateAsync(
        MtFs7GenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Compute the company income tax return and self-assessment of a year of assessment from the ledger and the recorded tax adjustments: the accounting profit before tax, the add-backs and deductions, the approved donations, capital allowances and losses carried forward, the chargeable income, the 35 % charge, the relief against the tax and the allocation of the distributable profit to the five tax accounts. The Malta Tax and Customs Administration issues the return as a personalised spreadsheet to the registered tax practitioner and publishes no layout, so the XML is a working file and the figures are keyed into that spreadsheet.
    /// </summary>
    WithRawResponseTask<MtCompanyTaxGenerateDeclarationsResponse> MtCompanyTaxGenerateAsync(
        MtCompanyTaxGenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Build the annual return of a year: the company number, registered office and made-up-to date, the share capital, the register of members, the directors and the company secretary and the accounts summary, as the figures the Malta Business Registry asks for on its own screens, plus the printed Annual Return Form of the Seventh Schedule filled in as a PDF for signing.
    /// </summary>
    WithRawResponseTask<MtAnnualReturnGenerateDeclarationsResponse> MtAnnualReturnGenerateAsync(
        MtAnnualReturnGenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Generate JPK_FA(4), the on-demand structure with every sales invoice issued in a period, its VAT bases per rate and one row per invoice line. Filed only when the tax office asks for it.
    /// </summary>
    WithRawResponseTask<PlJpkFaGenerateDeclarationsResponse> PlJpkFaGenerateAsync(
        PlJpkFaGenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Generate JPK_KR(1), the on-demand structure with the chart of accounts and its opening balances and turnover, the journal and the double entries behind it. Filed only when the tax office asks for it.
    /// </summary>
    WithRawResponseTask<PlJpkKrGenerateDeclarationsResponse> PlJpkKrGenerateAsync(
        PlJpkKrGenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Generate JPK_MAG(2), the on-demand structure with the warehouse documents of one warehouse: goods received from outside (PZ) or internally (PW) and issued to a customer (WZ) or internally (RW). Filed only when the tax office asks for it.
    /// </summary>
    WithRawResponseTask<PlJpkMagGenerateDeclarationsResponse> PlJpkMagGenerateAsync(
        PlJpkMagGenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Generate PIT-11(29) for every person on the payroll of one year: the pay, the deductible costs, the advance withheld and the social and health contributions taken off it. One document per person, because that is how the form is filed, addressed to the tax office of the place of residence of that person (employee field plKodUrzedu); a person without that code is refused with 422.
    /// </summary>
    WithRawResponseTask<PlPit11GenerateDeclarationsResponse> PlPit11GenerateAsync(
        PlPit11GenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Generate CIT-8(34), the annual corporate income tax return, from the ledger of the year and the recorded tax adjustments. The tax office code and the small-taxpayer setting come from the e-Deklaracje compliance settings, the seat address from the JPK gateway settings. Names the annexes the figures would need, which are not produced. Answers 422 for a tax year that starts before 2025-01-01, which the CIT-8(34) schema does not accept.
    /// </summary>
    WithRawResponseTask<PlCit8GenerateDeclarationsResponse> PlCit8GenerateAsync(
        PlCit8GenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Compute the monthly ZUS DRA settlement from the payroll run of one month: the pension, disability, sickness, accident and health insurance contributions and the Labour Fund, Solidarity Fund and guaranteed benefits fund charges, each split between the insured person and the payer. The amounts are carried into Płatnik or ePłatnik by hand.
    /// </summary>
    WithRawResponseTask<PlZusDraComputeDeclarationsResponse> PlZusDraComputeAsync(
        PlZusDraComputeDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Build the KEDU file for one month: the ZUS DRA settlement and one ZUS RCA report per person on the payroll, in the schema kedu_5_4 that Płatnik and ePłatnik import. The payer REGON, short name and declaration deadline code come from the ZUS compliance settings; the insurance title code and working time of each person from the employee record.
    /// </summary>
    WithRawResponseTask<PlZusDraKeduDeclarationsResponse> PlZusDraKeduAsync(
        PlZusDraKeduDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Fill the published ZUS DRA form for one month and return it as a PDF. The amounts, the payer identity and the deadline code are the same ones the KEDU file carries; blocks the payroll does not hold (paid benefits, bridging pensions, income declaration of a self-paying person) stay empty.
    /// </summary>
    WithRawResponseTask<PlZusDraPdfDeclarationsResponse> PlZusDraPdfAsync(
        PlZusDraPdfDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Build the RO e-Transport declaration for an issued waybill: goods with their tariff codes and masses, the commercial partner, the route and the vehicle. The XML follows the ANAF eTransport v2 schema and is kept as a file on the waybill. Anything listed in blockers has to be filled in before /etransport/send will accept it.
    /// </summary>
    WithRawResponseTask<RoEtransportBuildDeclarationsResponse> RoEtransportBuildAsync(
        RoEtransportBuildDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Hand the RO e-Transport declaration for an issued waybill to ANAF under the SPV OAuth token in compliance settings, and return the upload index the UIT is read back with. Answers 422 while any field the ANAF validator requires is still missing.
    /// </summary>
    WithRawResponseTask<RoEtransportSubmitDeclarationsResponse> RoEtransportSubmitAsync(
        RoEtransportSubmitDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Read the outcome of an e-Transport declaration from ANAF by its upload index, under the SPV OAuth token in compliance settings. Returns the UIT code once the declaration validates.
    /// </summary>
    WithRawResponseTask<RoEtransportStatusDeclarationsResponse> RoEtransportStatusAsync(
        RoEtransportStatusDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Build the annual wage declaration (Lohndeklaration) to the AHV-IV-FAK from the approved payroll runs of the year as the CSV that AHVeasy imports under Lohndeklaration → CSV-Import der Lohndaten: one row per employee with the 18 columns of the AHVeasy template, the AHV-liable wage and the ALV wage.
    /// </summary>
    WithRawResponseTask<LiLohndeklarationGenerateDeclarationsResponse> LiLohndeklarationGenerateAsync(
        LiLohndeklarationGenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Build the annual wage list (Lohnliste) of a Liechtenstein employer from the approved payroll runs of the year as the XLSX file the tax administration's eLohnausweis / eLohnlisten application imports: one row per employee with PEID, name, birth date, address, gross wage, wage tax withheld and the settlement period.
    /// </summary>
    WithRawResponseTask<LiLohnlistenGenerateDeclarationsResponse> LiLohnlistenGenerateAsync(
        LiLohnlistenGenerateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Starts connecting the company to HMRC's VAT (MTD) API: returns the HMRC sign-in address the user opens in the browser to grant Nordlet the `read:vat` and `write:vat` scopes. HMRC sends the browser back to Nordlet's registered address with `code` and `state`, which are passed to `declarations/gb/hmrc/connect`. Answers 503 when Nordlet's HMRC application is not set up.
    /// </summary>
    WithRawResponseTask<GbHmrcAuthorizeUrlGetDeclarationsResponse> GbHmrcAuthorizeUrlGetAsync(
        GbHmrcAuthorizeUrlGetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Finishes connecting the company to HMRC: trades the `code` HMRC returned for the company's tokens and stores them in the `gb-hmrc-vat` settings. `state` must be the one of the sign-in address from `declarations/gb/hmrc/authorize-url/get`, else 422. HMRC lets the connection last 18 months; Nordlet renews the 4-hour access token itself.
    /// </summary>
    WithRawResponseTask<GbHmrcConnectDeclarationsResponse> GbHmrcConnectAsync(
        GbHmrcConnectDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Computes UK Corporation Tax for an accounting period of at most 12 months from its taxable total profits: the small profits rate when the augmented profits (taxable total profits plus `exemptDistributions`) do not exceed the lower limit, the main rate less marginal relief between the limits, the main rate above the upper limit. The limits are reduced by days for a period shorter than 12 months and divided by one plus `associatedCompanies` (those that carried on a trade or business in the period). A period that straddles 1 April of a year whose limits differ is split into parts by financial year. A `closeInvestmentHolding` company pays the main rate. Financial years 2022 to 2026 are known; another answers 422.
    /// </summary>
    WithRawResponseTask<GbCorporationTaxComputeDeclarationsResponse> GbCorporationTaxComputeAsync(
        GbCorporationTaxComputeDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The facts of one accounting period that the Company Tax Return (CT600) and its computations need and the ledger does not hold: the company type (box 4), the associated companies, the small companies regime and the section 477 audit exemption of the accounts, the tax adjustments to the profit per the accounts, the capital allowances and balancing charges, the trading losses brought forward, the chargeable gains, the qualifying donations, the tax already paid, the declarant and the senior statutory auditor who signed the auditor’s report. The annual accounts to Companies House read the small companies regime, the section 477 audit exemption and the senior statutory auditor too. `year` is the fiscal year by the year in which it ends. A key that is absent has not been answered.
    /// </summary>
    WithRawResponseTask<GbReturnFactsGetDeclarationsResponse> GbReturnFactsGetAsync(
        GbReturnFactsGetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Replace the facts of one accounting period for the Company Tax Return. The `gb-ct-return` and `gb-annual-accounts` filings built afterwards read them; a key left out stays unanswered.
    /// </summary>
    WithRawResponseTask<GbReturnFactsSetDeclarationsResponse> GbReturnFactsSetAsync(
        GbReturnFactsSetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Records a benefit or expense of an employee that is not taxed through the payroll, for the P11D of the tax year that starts on 6 April of `taxYear`. `item.type` chooses the P11D section (A `asset-transferred`; B `payment`, `tax-on-notional-payments`; C `vouchers-or-credit-cards`; D `living-accommodation`; E `mileage-allowance`; F `car`; G `vans`; H `loan`; I `medical`; J `relocation`; K `services`; L `asset-available`; M `other-class-1a`, `other-non-class-1a`, `tax-paid-not-deducted`; N `expenses-travel-and-subsistence`, `expenses-entertainment`, `expenses-home-telephone`, `expenses-non-qualifying-relocation`, `expenses-other`). Amounts are the cash equivalents the employer works out; for a cost item the cash equivalent is the cost less the amount made good. The `gb-p11db` filing sends these P11Ds with the P11D(b), whose total benefit adds the items liable to Class 1A. Answers 422 for a rule of HMRC's business rules the item breaks and 409 for a second item of a kind HMRC takes once per employee.
    /// </summary>
    WithRawResponseTask<GbP11DItemsCreateDeclarationsResponse> GbP11DItemsCreateAsync(
        GbP11DItemsCreateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Lists the P11D items of a tax year, optionally of one employee, with their section, cash equivalent and whether they count for Class 1A.
    /// </summary>
    WithRawResponseTask<GbP11DItemsListDeclarationsResponse> GbP11DItemsListAsync(
        GbP11DItemsListDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Deletes a P11D item.
    /// </summary>
    WithRawResponseTask<GbP11DItemsDeleteDeclarationsResponse> GbP11DItemsDeleteAsync(
        GbP11DItemsDeleteDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Gives the P45 figures of an employee who has left (`terminationDate` set): the employer PAYE reference, the employee's National Insurance number, name, leaving date, payroll number, gender, date of birth and address, whether Student Loan deductions are to continue, the tax code at the leaving date with the Week 1/Month 1 mark, and the pay and tax of the tax year of the leaving date from the approved payroll runs. With a cumulative code the totals are the last entries of box 7 with the tax week or month of the last payment; with a Week 1/Month 1 code they are this employment's pay and tax of box 8. Nordlet does not print the P45 form.
    /// </summary>
    WithRawResponseTask<GbP45GetDeclarationsResponse> GbP45GetAsync(
        GbP45GetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Lists the company's VAT return periods as HMRC holds them: open (`status` O) or fulfilled (F). Without `status`, `from` and `to` are required and at most 366 days apart. `device` carries the facts of the user's browser that HMRC requires.
    /// </summary>
    WithRawResponseTask<GbVatObligationsListDeclarationsResponse> GbVatObligationsListAsync(
        GbVatObligationsListDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Reads a VAT return the company submitted to HMRC, by the `periodKey` of its obligation. Answers 404 when HMRC has no return for the period.
    /// </summary>
    WithRawResponseTask<GbVatReturnsGetDeclarationsResponse> GbVatReturnsGetAsync(
        GbVatReturnsGetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Lists the company's VAT liabilities HMRC holds whose period ends between `from` (2017-12-01 or later) and `to` (today or earlier), at most 365 days apart.
    /// </summary>
    WithRawResponseTask<GbVatLiabilitiesListDeclarationsResponse> GbVatLiabilitiesListAsync(
        GbVatLiabilitiesListDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Lists the VAT payments HMRC received from the company between `from` (2017-12-01 or later) and `to` (today or earlier), at most 365 days apart.
    /// </summary>
    WithRawResponseTask<GbVatPaymentsListDeclarationsResponse> GbVatPaymentsListAsync(
        GbVatPaymentsListDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns the penalties HMRC applied to the company's VAT account in the last 24 months as HMRC answers them: `totalisations`, `lateSubmissionPenalty` and `latePaymentPenalty`.
    /// </summary>
    WithRawResponseTask<Dictionary<string, object?>> GbVatPenaltiesGetAsync(
        GbVatPenaltiesGetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The Form 941 figures of a quarter from the approved US payroll runs whose pay date (the period end without one) falls in it: line 1 the employees paid for the pay period that includes the 12th of the quarter's last month, line 2 the wages, line 3 the federal income tax withheld, lines 5a, 5c and 5d the social security, Medicare and Additional Medicare wages with their tax at 12.4%, 2.9% and 0.9%, line 7 the fractions of cents between those and the amounts withheld and owed, lines 10 and 12, and line 16 the liability of each month by pay date with the liability of each pay date for Schedule B. `deposits` (the deposits made for the quarter) fills line 13 and line 14 or 15. Lines 5b, 5f, 8, 9 and 11 are not filled. Answers 422 for a company outside the US.
    /// </summary>
    WithRawResponseTask<Us941GetDeclarationsResponse> Us941GetAsync(
        Us941GetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The Form 940 figures of a year from the approved US payroll runs paid in it: line 1a the state of the employees paid (the `usWorkState` employee option) or line 1b when there are several, line 3 the payments to employees, line 5 the part of each employee's payments above $7,000, line 7 the taxable FUTA wages, line 8 at 0.6%, line 12, and Part 5 with the liability of each quarter when line 12 is more than $500. Exempt payments (line 4), the state unemployment tax adjustments (lines 9 and 10) and the credit reduction of Schedule A (line 11) are not filled. Answers 422 for a company outside the US.
    /// </summary>
    WithRawResponseTask<Us940GetDeclarationsResponse> Us940GetAsync(
        Us940GetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The Forms W-2 of a year, one per employee paid in an approved US payroll run of the year, and the Form W-3 totals: box a the employee's `personalCode` (the social security number), box e the name, boxes 1 to 6 the wages, the federal income tax, the social security wages and tax and the Medicare wages and tax (with the Additional Medicare Tax), and boxes 15 to 17 for Delaware with the company's `deWithholdingAccount`; W-3 box c the number of forms and box e the company's `ein`. Answers 422 for a company outside the US.
    /// </summary>
    WithRawResponseTask<UsW2ListDeclarationsResponse> UsW2ListAsync(
        UsW2ListDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The federal income tax return of the fiscal year that ends in `year`, chosen by the legal form: Form 1120 for a corporation, Form 1120-S for an S corporation, Form 1065 for a partnership, and for an LLC the return of the filing option `usLlcTaxReturn`. `page1` gives the income and deduction lines filled from the statement rows of the form (`ledger/statement-rows/list` with `scheme`) and the total lines computed as the form says (Form 1120 lines 1c, 3, 11, 27 and 28; Form 1120-S lines 1c, 3, 6, 21 and 22; Form 1065 lines 1c, 3, 8, 16c, 22 and 23); line 1b is the debit balance of the returns and allowances accounts. `scheduleL` gives each Schedule L line at the beginning and end of the year, `otherLines` the Schedule K and M-1 lines. Answers 422 for a company outside the US, a sole proprietorship, and an LLC without `usLlcTaxReturn`.
    /// </summary>
    WithRawResponseTask<UsIncomeTaxReturnGetDeclarationsResponse> UsIncomeTaxReturnGetAsync(
        UsIncomeTaxReturnGetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The Forms 1099-NEC of a calendar year: one per partner marked with `identifiers.nonemployeeCompensation` = `yes` whose payments in the year reach the threshold (2026: $2,000), box 1 the payments on its registered purchase invoices less those on its credit notes, by payment date, in the company currency at the invoice rate, without settlements by credit note or advance. A partner whose Form W-9 tax classification is a C or S corporation (`c-corporation`, `s-corporation`, `llc-c`, `llc-s`) is listed in `excluded`. The recipient name type is `I` for a partner of type `person` and `B` otherwise. Answers 422 for a company outside the US and for a year whose threshold Nordlet does not have.
    /// </summary>
    WithRawResponseTask<Us1099NecListDeclarationsResponse> Us1099NecListAsync(
        Us1099NecListDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The Delaware withholding of a month (YYYY-MM), a quarter (YYYY-Qn) or a year (YYYY) from the approved US payroll runs paid in it: the employees with Delaware income tax withheld, their wages and the tax withheld, and `wthTax`, the boxes of Form WTH-TAX (taxpayer ID `deWithholdingAccount`, the tax period, line 1 the tax withheld, line 2 the amount remitted, here equal to line 1). Answers 422 for a company outside the US.
    /// </summary>
    WithRawResponseTask<UsDeWithholdingGetDeclarationsResponse> UsDeWithholdingGetAsync(
        UsDeWithholdingGetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The lines of the Delaware annual reconciliation, Form WTH-REC, of a year from the approved US payroll runs paid in it: line 1 the Delaware wages, line 2 the number of Forms W-2, line 3 the Delaware income tax withheld, and the withholding worksheet of tax withheld by month of the pay date. `taxPaid` is the tax paid to the Division of Revenue in each month, January to December; with it the response fills the tax paid column, line 4, line 5a (overpayment), line 5b (balance due) and line 6 (total remittance), without it those are null. Answers 422 for a company outside the US.
    /// </summary>
    WithRawResponseTask<UsDeWithholdingReconciliationGetDeclarationsResponse> UsDeWithholdingReconciliationGetAsync(
        UsDeWithholdingReconciliationGetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The Delaware unemployment insurance figures of a quarter from the approved US payroll runs paid in it, for the employees charged Delaware unemployment insurance: the total wages, the wages above each employee's yearly wage base, the taxable wages, the contributions, and each employee with the social security number (`personalCode`) and the wages of the quarter. `uc8` gives the lines of Form UC-8: line 1 the covered workers of each month in a payroll period that includes the 12th, lines 2 to 4 the gross covered, excess and taxable wages, line 5 the taxable wages multiplied by the rate of the runs, line 7 line 5 less line 6 and line 10 lines 7, 8 and 9; lines 6 (approved credit), 8 (interest) and 9 (penalty) are `approvedCredit`, `interest` and `penalty` when given, otherwise null and counted as zero. `uc8a` gives Form UC-8A in pages of 30 rows (social security number, first initial, last name, gross covered wages; Nordlet keeps no middle initial) with line 31 of each page, line 32 the total of the pages after the first and line 33 the grand total. Answers 422 for a company outside the US.
    /// </summary>
    WithRawResponseTask<UsDeUnemploymentGetDeclarationsResponse> UsDeUnemploymentGetAsync(
        UsDeUnemploymentGetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The Delaware gross receipts tax of a month (YYYY-MM) or a quarter (YYYY-Qn) for one business activity of the company's license: the net amounts of the sale invoices issued in the period (credit notes subtracted, advance invoices left out because the final invoice carries the sale, amounts in another currency at the rate stored on the invoice), less `excludedReceipts` (receipts from outside Delaware and from related entities, which the caller states), less the monthly or quarterly deduction of the activity, at the rate of the activity in 30 Del. C. chapters 23, 25, 27 and 29. An invoice in another currency without a stored rate is left out with a warning. Answers 422 for a company outside the US.
    /// </summary>
    WithRawResponseTask<UsDeGrossReceiptsGetDeclarationsResponse> UsDeGrossReceiptsGetAsync(
        UsDeGrossReceiptsGetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The sales of a US company per state between two issue dates, to see where its sales may oblige it to collect a state's sales tax: the number and net amount of the issued sale invoices and credit notes (subtracted) by the state of the document's `deliveryAddress`, else of the customer's address (`subdivision`), the sales delivered in the US without a state, and the sales delivered outside the US. Advance invoices are left out because the final invoice carries the sale; amounts in another currency are at the rate stored on the invoice, and an invoice without one is left out with a warning. Answers 422 for a company outside the US.
    /// </summary>
    WithRawResponseTask<UsStateSalesGetDeclarationsResponse> UsStateSalesGetAsync(
        UsStateSalesGetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The sales tax a US company charged between two issue dates, per state (`salesTaxJurisdiction` of the document), for its state sales tax returns: the number of issued invoices and credit notes (subtracted) with sales tax, their net amount split into `taxableSales` and `exemptSales` (documents charged no sales tax under the customer's certificate of exemption, `salesTaxExemptionId`), and their sales tax, which `sales/invoices/issue` credited to the sales tax payable account. Amounts in another currency are at the rate stored on the document, and a document without one is left out with a warning. Answers 422 for a company outside the US.
    /// </summary>
    WithRawResponseTask<UsSalesTaxGetDeclarationsResponse> UsSalesTaxGetAsync(
        UsSalesTaxGetDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The Delaware franchise tax of a domestic corporation for its annual franchise tax report, by 8 Del. C. § 503: the authorized shares method on the total of `authorizedShares`, and, when `issuedShares` and `totalGrossAssets` (the total assets of Form 1120 Schedule L) are given, the assumed par value capital method, where a share class without `parValue` has no par value; `tax` is the lesser of the two (at least $175 and $400, at most $200,000), or $250,000 for a Large Corporate Filer. `annualReportFee` is the filing fee of a non-exempt domestic corporation, paid with the report. Answers 422 for a company outside the US.
    /// </summary>
    WithRawResponseTask<UsDeFranchiseTaxComputeDeclarationsResponse> UsDeFranchiseTaxComputeAsync(
        UsDeFranchiseTaxComputeDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The hours worked in each workweek that touches the period, per employee of a US company (or the one `employeeId`), for the overtime and records of the Fair Labor Standards Act: the workweek starts on the employee's `usWorkweekStart` day and runs 7 days; the hours are those entered on the work and business-trip days of the timesheets; `overtimeHours` are the hours above 40 in the workweek, 0 for an employee whose `usFlsaExempt` is yes. An employee without `usWorkweekStart` is left out with a warning. Overtime pay is entered on the payroll run as an addition of payment type `overtime-pay` with its hours. Answers 422 for a company outside the US.
    /// </summary>
    WithRawResponseTask<UsWorkweeksListDeclarationsResponse> UsWorkweeksListAsync(
        UsWorkweeksListDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The payroll and time records that 29 CFR 516.2(a) requires for each employee of a US company (or the one `employeeId`) over the period: name and `code`, home address with zip code, date of birth when the employee is under 19 on `from`, `usSex`, the occupation (the position of a contract of the period), the day and time the workweek begins (`usWorkweekStart`, `usWorkweekStartTime`), the hours of each workday and workweek with the regular hourly rate of a workweek with overtime and the straight-time earnings of the workweek (hourly contracts), and for each approved payroll run that overlaps the period the basis of pay, the regular pay, the overtime pay and hours, the straight-time earnings and the overtime premium (the overtime pay less the overtime hours at the hourly rate), the additions and deductions, the total wages, the pay date and the pay period. Figures that need an hourly contract are null without one, with a warning; missing employee data is listed in `warnings`. Answers 422 for a company outside the US.
    /// </summary>
    WithRawResponseTask<UsFlsaRecordsListDeclarationsResponse> UsFlsaRecordsListAsync(
        UsFlsaRecordsListDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Lists the filing systems the company can configure: those of the company country (or of `country` when given), the EU-wide systems and the cross-border e-invoicing systems `it_sdi`, `pl_ksef` and `ro_efactura`. Each row carries the stored values, with a secret or certificate field shown as `__secret_set__` and the fields taken from the company profile filled from it. Each field carries its `label` in the language of `Accept-Language` (English otherwise) when Nordlet has one, and a `select` field its allowed values in `options`. Set the values with `declarations/configs/update` {system, config: {key: value}}.
    /// </summary>
    WithRawResponseTask<ConfigsListDeclarationsResponse> ConfigsListAsync(
        ConfigsListDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Stores the settings of one filing system for the company, merging the given fields into the stored ones. A secret or certificate value is encrypted before it is stored, an empty string clears a field, and `__secret_set__` leaves a stored secret unchanged. Answers 422 for an unknown system.
    /// </summary>
    WithRawResponseTask<ConfigsUpdateDeclarationsResponse> ConfigsUpdateAsync(
        ConfigsUpdateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Stores a PEM certificate, a PEM private key or a PKCS#12 bundle (base64 in `content`, opened with `passphrase` when it needs one) in the settings of the filing system and replaces the earlier upload of the same kind; for a PEM certificate the fingerprint, subject, issuer and validity dates are recorded. Answers 422 when the system is unknown or does not authenticate with a certificate. Returns the full certificate list of the company.
    /// </summary>
    WithRawResponseTask<CertificatesUploadDeclarationsResponse> CertificatesUploadAsync(
        CertificatesUploadDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Lists the certificates and private keys stored for the filing systems of the company, ordered by system and field, each with its validity facts and health (`ok`, `expiring`, `expired` or `unknown`).
    /// </summary>
    WithRawResponseTask<CertificatesListDeclarationsResponse> CertificatesListAsync(
        CertificatesListDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Removes the certificate or the private key (`fieldKey`) of a filing system from the settings of the company and from the certificate list, and returns the remaining certificates.
    /// </summary>
    WithRawResponseTask<CertificatesDeleteDeclarationsResponse> CertificatesDeleteAsync(
        CertificatesDeleteDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Lists the filing deadlines Nordlet can file by itself for the country of the company: for each, whether automatic filing is switched on, whether the rule applies to the company profile, whether its filing system is configured, the state of its certificate and whether it would go to the test or the production service.
    /// </summary>
    WithRawResponseTask<AutomationListDeclarationsResponse> AutomationListAsync(
        AutomationListDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Switches automatic filing of one deadline on or off for the company and returns the list of `declarations/automation/list`. Answers 422 when the deadline is not one Nordlet files, or when switching on while the filing system is connected to the test service of the administration (unless the company is a sandbox), is not configured, or has no valid certificate.
    /// </summary>
    WithRawResponseTask<AutomationUpdateDeclarationsResponse> AutomationUpdateAsync(
        AutomationUpdateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sends a submission that is still in status `generated` through its filing system once more, with the stored file or, when none was stored yet, a freshly generated one, and returns the updated submission. Answers 409 when the submission is already submitted, accepted or rejected.
    /// </summary>
    WithRawResponseTask<SubmissionsRetryDeclarationsResponse> SubmissionsRetryAsync(
        SubmissionsRetryDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sends a submission whose `confirmationPending` is true once more with the stored file and the token the administration handed back with its warnings (the advis of Erhvervsstyrelsen's Regnskab Indberet, which files the annual report only when it is sent again with that token), and returns the updated submission. Answers 409 when the submission is not waiting for a confirmation.
    /// </summary>
    WithRawResponseTask<SubmissionsConfirmDeclarationsResponse> SubmissionsConfirmAsync(
        SubmissionsConfirmDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Builds the file of a submitted or accepted submission again from the current data, the way it was built for that submission, and compares it with the file that was filed. `needed` is false when the two carry the same data: a correction would file the same return again. `changes` lists what differs, at most 500 entries (`changeCount` counts them all): for an XML file each element or attribute by its path below the root element (`field`), for another text file each line that is only in the filed file or only in the new one (`line`, its line number in that file); `filed` and `current` are the two values, null where the field or line is missing on that side. Dates and times of the moment a file was built (ISO date-times, and the dates of both builds written as YYYY-MM-DD, YYYYMMDD, DD.MM.YYYY or DDMMYYYY) are not counted as differences. A ZIP or PDF file is compared byte by byte and lists no `changes`. Answers 422 for a submission that is not submitted or accepted, whose deadline Nordlet cannot correct, or that has no stored file.
    /// </summary>
    WithRawResponseTask<SubmissionsCorrectionPreviewDeclarationsResponse> SubmissionsCorrectionPreviewAsync(
        SubmissionsCorrectionPreviewDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Builds the Lithuanian i.SAF register file of a month (`dataType` F both registers, S sale invoices only, P purchase invoices only), stores it and creates a submission in status `generated` for the obligation `lt-isaf`, the only obligation accepted. The XML alone comes from `declarations/lt/isaf/generate`; the submission is moved on with `declarations/submissions/mark`.
    /// </summary>
    WithRawResponseTask<SubmissionsCreateDeclarationsResponse> SubmissionsCreateAsync(
        SubmissionsCreateDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Records by hand that a submission was sent, accepted or rejected, with the reference and message of the administration when given. The allowed moves are `generated` to `submitted` and `submitted` to `accepted` or `rejected`; any other move answers 409. A submission without a transport system is marked as sent manually.
    /// </summary>
    WithRawResponseTask<SubmissionsMarkDeclarationsResponse> SubmissionsMarkAsync(
        SubmissionsMarkDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Lists the declaration submissions of the company, newest first, filterable by `obligation`, `status`, `periodYear` and `periodMonth` and sortable by `createdAt`, `periodYear`, `obligation`, `period` (the year, then the month), `fileName`, `status` and `externalRef`. `canAmend` is true on the newest submitted or accepted send of a period (per document for a deadline filed as one document per person) whose filing can be corrected; `correction` names the fields `calendar/submit` with `amend: true` takes for it.
    /// </summary>
    WithRawResponseTask<SubmissionsListDeclarationsResponse> SubmissionsListAsync(
        SubmissionsListDeclarationsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
