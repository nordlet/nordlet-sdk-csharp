using NordletApi;
using NordletApi.Test.Unit.MockServer;
using NordletApi.Test.Utils;
using NUnit.Framework;

namespace NordletApi.Test.Unit.MockServer.Declarations;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class HuTerminationCalculateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "employeeId": "x",
              "terminationDate": "2023-01-15",
              "payDate": "2023-01-15"
            }
            """;

        const string mockResponse = """
            {
              "employeeId": "employeeId",
              "employeeName": "employeeName",
              "contractId": "contractId",
              "contractNo": "contractNo",
              "terminationType": "employer_notice",
              "releaseFrom": "releaseFrom",
              "terminationDate": "2023-01-15",
              "payDate": "2023-01-15",
              "payoutYear": 1000000,
              "payoutMonth": 1000000,
              "dailySupplementAverage": "dailySupplementAverage",
              "periods": [
                {
                  "kind": "worked",
                  "year": 1000000,
                  "month": 1000000,
                  "periodFrom": "periodFrom",
                  "periodTo": "periodTo",
                  "workingDays": 1000000,
                  "monthWorkingDays": 1000000,
                  "baseSalary": "baseSalary",
                  "dailySupplement": "dailySupplement",
                  "amount": "amount",
                  "paymentType": "paymentType"
                },
                {
                  "kind": "worked",
                  "year": 1000000,
                  "month": 1000000,
                  "periodFrom": "periodFrom",
                  "periodTo": "periodTo",
                  "workingDays": 1000000,
                  "monthWorkingDays": 1000000,
                  "baseSalary": "baseSalary",
                  "dailySupplement": "dailySupplement",
                  "amount": "amount",
                  "paymentType": "paymentType"
                }
              ],
              "leaveYears": [
                {
                  "year": 1000000,
                  "entitledDaysFullYear": 1000000,
                  "calendarDaysEmployed": 1000000,
                  "calendarDaysInYear": 1000000,
                  "proRatedEntitledDays": 1.1,
                  "usedDays": "usedDays",
                  "unusedDays": "unusedDays",
                  "source": "leave_balance"
                },
                {
                  "year": 1000000,
                  "entitledDaysFullYear": 1000000,
                  "calendarDaysEmployed": 1000000,
                  "calendarDaysInYear": 1000000,
                  "proRatedEntitledDays": 1.1,
                  "usedDays": "usedDays",
                  "unusedDays": "unusedDays",
                  "source": "leave_balance"
                }
              ],
              "totalUnusedLeaveDays": "totalUnusedLeaveDays",
              "leavePayoutDailyRate": "leavePayoutDailyRate",
              "leavePayoutAmount": "leavePayoutAmount",
              "severanceMonths": 1000000,
              "severanceAmount": "severanceAmount",
              "gross": "gross",
              "additions": [
                {
                  "name": "name",
                  "amount": "amount",
                  "taxable": true,
                  "paymentType": "paymentType",
                  "periodFrom": "periodFrom",
                  "periodTo": "periodTo"
                },
                {
                  "name": "name",
                  "amount": "amount",
                  "taxable": true,
                  "paymentType": "paymentType",
                  "periodFrom": "periodFrom",
                  "periodTo": "periodTo"
                }
              ],
              "totalGross": "totalGross",
              "taxPreview": {
                "incomeTax": "incomeTax",
                "employeeContributions": "employeeContributions",
                "employerContributions": "employerContributions",
                "net": "net",
                "components": [
                  {
                    "code": "code",
                    "kind": "allowance",
                    "base": "base",
                    "rate": "rate",
                    "amount": "amount",
                    "paymentType": "paymentType"
                  },
                  {
                    "code": "code",
                    "kind": "allowance",
                    "base": "base",
                    "rate": "rate",
                    "amount": "amount",
                    "paymentType": "paymentType"
                  }
                ]
              },
              "warnings": [
                "warnings",
                "warnings"
              ],
              "source": "source"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v1/declarations/hu/termination/calculate")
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

        var response = await Client.Declarations.HuTerminationCalculateAsync(
            new HuTerminationCalculateDeclarationsRequest
            {
                EmployeeId = "x",
                TerminationType = null,
                TerminationDate = new DateOnly(2023, 1, 15),
                PayDate = new DateOnly(2023, 1, 15),
                NoticeDate = null,
                ReleaseFrom = null,
                SalaryChanges = null,
                ChildrenUnder16 = null,
                DisabledChildren = null,
                SeveranceMonths = null,
                IncludeWorkedPeriod = null,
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
              "terminationDate": "2026-07-01",
              "payDate": "2026-07-01"
            }
            """;

        const string mockResponse = """
            {
              "employeeId": "employeeId",
              "employeeName": "employeeName",
              "contractId": "contractId",
              "contractNo": "contractNo",
              "terminationType": "employer_notice",
              "releaseFrom": "releaseFrom",
              "terminationDate": "2026-07-01",
              "payDate": "2026-07-01",
              "payoutYear": 1000000,
              "payoutMonth": 1000000,
              "dailySupplementAverage": "dailySupplementAverage",
              "periods": [
                {
                  "kind": "worked",
                  "year": 1000000,
                  "month": 1000000,
                  "periodFrom": "periodFrom",
                  "periodTo": "periodTo",
                  "workingDays": 1000000,
                  "monthWorkingDays": 1000000,
                  "baseSalary": "baseSalary",
                  "dailySupplement": "dailySupplement",
                  "amount": "amount",
                  "paymentType": "paymentType"
                }
              ],
              "leaveYears": [
                {
                  "year": 1000000,
                  "entitledDaysFullYear": 1000000,
                  "calendarDaysEmployed": 1000000,
                  "calendarDaysInYear": 1000000,
                  "proRatedEntitledDays": 1.1,
                  "usedDays": "usedDays",
                  "unusedDays": "unusedDays",
                  "source": "leave_balance"
                }
              ],
              "totalUnusedLeaveDays": "totalUnusedLeaveDays",
              "leavePayoutDailyRate": "leavePayoutDailyRate",
              "leavePayoutAmount": "leavePayoutAmount",
              "severanceMonths": 1000000,
              "severanceAmount": "severanceAmount",
              "gross": "gross",
              "additions": [
                {
                  "name": "name",
                  "amount": "amount",
                  "taxable": true,
                  "paymentType": "paymentType",
                  "periodFrom": "periodFrom",
                  "periodTo": "periodTo"
                }
              ],
              "totalGross": "totalGross",
              "taxPreview": {
                "incomeTax": "incomeTax",
                "employeeContributions": "employeeContributions",
                "employerContributions": "employerContributions",
                "net": "net",
                "components": [
                  {
                    "code": "code",
                    "kind": "allowance",
                    "amount": "amount"
                  }
                ]
              },
              "warnings": [
                "warnings"
              ],
              "source": "source"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v1/declarations/hu/termination/calculate")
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

        var response = await Client.Declarations.HuTerminationCalculateAsync(
            new HuTerminationCalculateDeclarationsRequest
            {
                EmployeeId = "employeeId",
                TerminationDate = new DateOnly(2026, 7, 1),
                PayDate = new DateOnly(2026, 7, 1),
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
