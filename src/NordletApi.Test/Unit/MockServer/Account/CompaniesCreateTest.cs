using NordletApi;
using NordletApi.Test.Unit.MockServer;
using NordletApi.Test.Utils;
using NUnit.Framework;

namespace NordletApi.Test.Unit.MockServer.Account;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CompaniesCreateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "name": "x"
            }
            """;

        const string mockResponse = """
            {
              "id": "x",
              "name": "name",
              "code": "code",
              "vatCode": "vatCode",
              "role": "role",
              "isSandbox": true,
              "cashBasis": true,
              "countryCode": "countryCode",
              "baseCurrency": "baseCurrency",
              "isVatPayer": true,
              "vatPeriod": "monthly",
              "fiscalYearEndMonth": 1000000
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v1/account/companies/create")
                    .WithHeader("Content-Type", "application/json")
                    .UsingPost()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Account.CompaniesCreateAsync(
            new CompaniesCreateAccountRequest
            {
                Name = "x",
                Code = null,
                VatCode = null,
                SmeExemptionNumber = null,
                Identifiers = null,
                IsVatPayer = null,
                VatPeriod = null,
                VatPeriodEndMonth = null,
                FiscalYearEndMonth = null,
                FiscalYearEndDay = null,
                FiscalYearWeekday = null,
                FiscalYearWeekRule = null,
                TimeZone = null,
                FilingOptions = null,
                Address = null,
                Email = null,
                Phone = null,
                Iban = null,
                BankName = null,
                BankBic = null,
                BankCode = null,
                BankBranchCode = null,
                BankAccountNumber = null,
                InvoicePrefix = null,
                DefaultInvoiceLocale = null,
                DefaultInvoiceNote = null,
                PeppolId = null,
                SepaCreditorId = null,
                DefaultInvoiceCurrency = null,
                LegalForm = null,
                RegistryName = null,
                IncorporatedOn = null,
                ShareCapital = null,
                AccountsKeptBy = null,
                BookkeeperName = null,
                AuditorName = null,
                AuditorRegistrationNumber = null,
                AuditRequired = null,
                CountryCode = null,
                BaseCurrency = null,
                IsSandbox = null,
                SeedSampleData = null,
                CashBasis = null,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string requestJson = """
            {
              "name": "name"
            }
            """;

        const string mockResponse = """
            {
              "id": "id",
              "name": "name",
              "code": "code",
              "vatCode": "vatCode",
              "role": "role",
              "isSandbox": true,
              "cashBasis": true,
              "countryCode": "countryCode",
              "baseCurrency": "baseCurrency",
              "isVatPayer": true,
              "vatPeriod": "monthly",
              "fiscalYearEndMonth": 1000000
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v1/account/companies/create")
                    .WithHeader("Content-Type", "application/json")
                    .UsingPost()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Account.CompaniesCreateAsync(
            new CompaniesCreateAccountRequest { Name = "name" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
