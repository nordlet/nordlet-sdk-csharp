using NordletApi;
using NordletApi.Test.Unit.MockServer;
using NordletApi.Test.Utils;
using NUnit.Framework;

namespace NordletApi.Test.Unit.MockServer.Payroll;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class RunsCreateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {}
            """;

        const string mockResponse = """
            {
              "id": "x",
              "year": 1000000,
              "month": 1000000,
              "frequency": "monthly",
              "periodStart": "periodStart",
              "periodEnd": "periodEnd",
              "taxYear": 1000000,
              "taxPeriod": 1000000,
              "countryCode": "countryCode",
              "payDate": "2023-01-15",
              "status": "draft",
              "grossTotal": "grossTotal",
              "taxAllowanceTotal": "taxAllowanceTotal",
              "incomeTaxTotal": "incomeTaxTotal",
              "employeeContributionsTotal": "employeeContributionsTotal",
              "employerContributionsTotal": "employerContributionsTotal",
              "componentTotals": [
                {
                  "code": "code",
                  "kind": "allowance",
                  "amount": "amount",
                  "rate": "rate",
                  "base": "base",
                  "paymentType": "paymentType"
                },
                {
                  "code": "code",
                  "kind": "allowance",
                  "amount": "amount",
                  "rate": "rate",
                  "base": "base",
                  "paymentType": "paymentType"
                }
              ],
              "netTotal": "netTotal",
              "paidAmount": "paidAmount",
              "journalTransactionId": "x",
              "notes": "notes",
              "warnings": [
                "warnings",
                "warnings"
              ],
              "createdAt": "2024-01-15T09:30:00.000Z",
              "approvedAt": "2024-01-15T09:30:00.000Z",
              "reversedAt": "2024-01-15T09:30:00.000Z",
              "reversalJournalTransactionId": "x",
              "reversalReason": "reversalReason",
              "lines": [
                {
                  "id": "x",
                  "employeeId": "x",
                  "contractId": "x",
                  "employeeName": "employeeName",
                  "gross": "gross",
                  "natura": "natura",
                  "additions": [
                    {
                      "name": "name",
                      "amount": "amount",
                      "taxable": true,
                      "paymentType": "paymentType",
                      "hours": "hours",
                      "periodFrom": "periodFrom",
                      "periodTo": "periodTo"
                    },
                    {
                      "name": "name",
                      "amount": "amount",
                      "taxable": true,
                      "paymentType": "paymentType",
                      "hours": "hours",
                      "periodFrom": "periodFrom",
                      "periodTo": "periodTo"
                    }
                  ],
                  "deductions": [
                    {
                      "name": "name",
                      "amount": "amount"
                    },
                    {
                      "name": "name",
                      "amount": "amount"
                    }
                  ],
                  "taxableBase": "taxableBase",
                  "taxAllowance": "taxAllowance",
                  "incomeTax": "incomeTax",
                  "employeeContributions": "employeeContributions",
                  "employerContributions": "employerContributions",
                  "components": [
                    {
                      "code": "code",
                      "kind": "allowance",
                      "amount": "amount",
                      "rate": "rate",
                      "base": "base",
                      "paymentType": "paymentType"
                    },
                    {
                      "code": "code",
                      "kind": "allowance",
                      "amount": "amount",
                      "rate": "rate",
                      "base": "base",
                      "paymentType": "paymentType"
                    }
                  ],
                  "net": "net",
                  "daysWorked": "daysWorked",
                  "hoursWorked": "hoursWorked",
                  "registeredDays": "registeredDays",
                  "averageHourlyEarnings": "averageHourlyEarnings"
                },
                {
                  "id": "x",
                  "employeeId": "x",
                  "contractId": "x",
                  "employeeName": "employeeName",
                  "gross": "gross",
                  "natura": "natura",
                  "additions": [
                    {
                      "name": "name",
                      "amount": "amount",
                      "taxable": true,
                      "paymentType": "paymentType",
                      "hours": "hours",
                      "periodFrom": "periodFrom",
                      "periodTo": "periodTo"
                    },
                    {
                      "name": "name",
                      "amount": "amount",
                      "taxable": true,
                      "paymentType": "paymentType",
                      "hours": "hours",
                      "periodFrom": "periodFrom",
                      "periodTo": "periodTo"
                    }
                  ],
                  "deductions": [
                    {
                      "name": "name",
                      "amount": "amount"
                    },
                    {
                      "name": "name",
                      "amount": "amount"
                    }
                  ],
                  "taxableBase": "taxableBase",
                  "taxAllowance": "taxAllowance",
                  "incomeTax": "incomeTax",
                  "employeeContributions": "employeeContributions",
                  "employerContributions": "employerContributions",
                  "components": [
                    {
                      "code": "code",
                      "kind": "allowance",
                      "amount": "amount",
                      "rate": "rate",
                      "base": "base",
                      "paymentType": "paymentType"
                    },
                    {
                      "code": "code",
                      "kind": "allowance",
                      "amount": "amount",
                      "rate": "rate",
                      "base": "base",
                      "paymentType": "paymentType"
                    }
                  ],
                  "net": "net",
                  "daysWorked": "daysWorked",
                  "hoursWorked": "hoursWorked",
                  "registeredDays": "registeredDays",
                  "averageHourlyEarnings": "averageHourlyEarnings"
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v1/payroll/runs/create")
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

        var response = await Client.Payroll.RunsCreateAsync(
            new RunsCreatePayrollRequest
            {
                Frequency = null,
                Year = null,
                Month = null,
                PeriodStart = null,
                IncludeNatura = null,
                GrossOverrides = null,
                Lines = null,
                Notes = null,
                PayDate = null,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string requestJson = """
            {}
            """;

        const string mockResponse = """
            {
              "id": "id",
              "year": 1000000,
              "month": 1000000,
              "frequency": "monthly",
              "periodStart": "periodStart",
              "periodEnd": "periodEnd",
              "taxYear": 1000000,
              "taxPeriod": 1000000,
              "countryCode": "countryCode",
              "payDate": "2026-07-01",
              "status": "draft",
              "grossTotal": "grossTotal",
              "taxAllowanceTotal": "taxAllowanceTotal",
              "incomeTaxTotal": "incomeTaxTotal",
              "employeeContributionsTotal": "employeeContributionsTotal",
              "employerContributionsTotal": "employerContributionsTotal",
              "componentTotals": [
                {
                  "code": "code",
                  "kind": "allowance",
                  "amount": "amount",
                  "rate": "rate",
                  "base": "base",
                  "paymentType": "paymentType"
                }
              ],
              "netTotal": "netTotal",
              "paidAmount": "paidAmount",
              "journalTransactionId": "journalTransactionId",
              "notes": "notes",
              "warnings": [
                "warnings"
              ],
              "createdAt": "2026-07-01T09:30:00.000Z",
              "approvedAt": "2026-07-01T09:30:00.000Z",
              "reversedAt": "2026-07-01T09:30:00.000Z",
              "reversalJournalTransactionId": "reversalJournalTransactionId",
              "reversalReason": "reversalReason",
              "lines": [
                {
                  "id": "id",
                  "employeeId": "employeeId",
                  "contractId": "contractId",
                  "employeeName": "employeeName",
                  "gross": "gross",
                  "natura": "natura",
                  "additions": [
                    {
                      "name": "name",
                      "amount": "amount",
                      "taxable": true
                    }
                  ],
                  "deductions": [
                    {
                      "name": "name",
                      "amount": "amount"
                    }
                  ],
                  "taxableBase": "taxableBase",
                  "taxAllowance": "taxAllowance",
                  "incomeTax": "incomeTax",
                  "employeeContributions": "employeeContributions",
                  "employerContributions": "employerContributions",
                  "components": [
                    {
                      "code": "code",
                      "kind": "allowance",
                      "amount": "amount"
                    }
                  ],
                  "net": "net",
                  "daysWorked": "daysWorked",
                  "hoursWorked": "hoursWorked",
                  "registeredDays": "registeredDays",
                  "averageHourlyEarnings": "averageHourlyEarnings"
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v1/payroll/runs/create")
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

        var response = await Client.Payroll.RunsCreateAsync(new RunsCreatePayrollRequest());
        JsonAssert.AreEqual(response, mockResponse);
    }
}
