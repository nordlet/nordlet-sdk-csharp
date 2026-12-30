using NordletApi;
using NordletApi.Test.Unit.MockServer;
using NordletApi.Test.Utils;
using NUnit.Framework;

namespace NordletApi.Test.Unit.MockServer.Payroll;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class TerminationsCalculateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "employeeId": "x",
              "terminationDate": "2023-01-15"
            }
            """;

        const string mockResponse = """
            {
              "countryCode": "countryCode",
              "employeeId": "x",
              "terminationDate": "2023-01-15",
              "monthlyBaseSalary": "monthlyBaseSalary",
              "unusedLeaveDays": "unusedLeaveDays",
              "unusedLeavePayout": "unusedLeavePayout",
              "severanceAmount": "severanceAmount",
              "totalTerminationGross": "totalTerminationGross",
              "countryBreakdown": {
                "countryBreakdown": "countryBreakdown"
              },
              "exitFiling": {
                "country": "country",
                "filingName": "filingName",
                "authority": "authority",
                "deadlineDays": 1000000,
                "deadlineUnit": "calendar",
                "exitCertificate": "exitCertificate"
              },
              "exitFilingPayload": {
                "country": "country",
                "formCode": "formCode",
                "format": "xml",
                "fileName": "fileName",
                "content": "content"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v1/payroll/terminations/calculate")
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

        var response = await Client.Payroll.TerminationsCalculateAsync(
            new TerminationsCalculatePayrollRequest
            {
                EmployeeId = "x",
                TerminationDate = new DateOnly(2023, 1, 15),
                UnusedLeaveDays = null,
                LeaveDivisorDays = null,
                SeveranceAmount = null,
                UnworkedNoticeDays = null,
                PayPeriodDays = null,
                StatutoryRedundancyPay = null,
                YearsOfService = null,
                PriorYearHolidayBase = null,
                CurrentYearHolidayBase = null,
                YtdSocialSecurityWages = null,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string requestJson = """
            {
              "employeeId": "employeeId",
              "terminationDate": "2026-07-01"
            }
            """;

        const string mockResponse = """
            {
              "countryCode": "countryCode",
              "employeeId": "employeeId",
              "terminationDate": "2026-07-01",
              "monthlyBaseSalary": "monthlyBaseSalary",
              "unusedLeaveDays": "unusedLeaveDays",
              "unusedLeavePayout": "unusedLeavePayout",
              "severanceAmount": "severanceAmount",
              "totalTerminationGross": "totalTerminationGross",
              "countryBreakdown": {
                "key": "value"
              },
              "exitFiling": {
                "country": "country",
                "filingName": "filingName",
                "authority": "authority",
                "deadlineDays": 1000000,
                "deadlineUnit": "calendar",
                "exitCertificate": "exitCertificate"
              },
              "exitFilingPayload": {
                "country": "country",
                "formCode": "formCode",
                "format": "xml",
                "fileName": "fileName",
                "content": "content"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v1/payroll/terminations/calculate")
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

        var response = await Client.Payroll.TerminationsCalculateAsync(
            new TerminationsCalculatePayrollRequest
            {
                EmployeeId = "employeeId",
                TerminationDate = new DateOnly(2026, 7, 1),
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
