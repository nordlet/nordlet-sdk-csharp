using NordletApi;
using NordletApi.Test.Unit.MockServer;
using NordletApi.Test.Utils;
using NUnit.Framework;

namespace NordletApi.Test.Unit.MockServer.Payroll;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class RunsPayslipPdfTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "runId": "x"
            }
            """;

        const string mockResponse = """
            {
              "fileName": "fileName",
              "contentType": "application/pdf",
              "data": "data",
              "status": "draft",
              "employeeCount": 1000000,
              "pages": [
                {
                  "employeeId": "x",
                  "employeeName": "employeeName",
                  "periodBreakdowns": [
                    {
                      "period": "period",
                      "periodFrom": "periodFrom",
                      "periodTo": "periodTo",
                      "gross": "gross",
                      "taxableGross": "taxableGross",
                      "nonTaxableAdditions": "nonTaxableAdditions",
                      "incomeTax": "incomeTax",
                      "employeeContributions": "employeeContributions",
                      "employerContributions": "employerContributions",
                      "postTaxDeductions": "postTaxDeductions",
                      "net": "net",
                      "items": [
                        {
                          "name": "name",
                          "paymentType": "paymentType",
                          "periodFrom": "periodFrom",
                          "periodTo": "periodTo",
                          "taxable": true,
                          "amount": "amount"
                        },
                        {
                          "name": "name",
                          "paymentType": "paymentType",
                          "periodFrom": "periodFrom",
                          "periodTo": "periodTo",
                          "taxable": true,
                          "amount": "amount"
                        }
                      ]
                    },
                    {
                      "period": "period",
                      "periodFrom": "periodFrom",
                      "periodTo": "periodTo",
                      "gross": "gross",
                      "taxableGross": "taxableGross",
                      "nonTaxableAdditions": "nonTaxableAdditions",
                      "incomeTax": "incomeTax",
                      "employeeContributions": "employeeContributions",
                      "employerContributions": "employerContributions",
                      "postTaxDeductions": "postTaxDeductions",
                      "net": "net",
                      "items": [
                        {
                          "name": "name",
                          "paymentType": "paymentType",
                          "periodFrom": "periodFrom",
                          "periodTo": "periodTo",
                          "taxable": true,
                          "amount": "amount"
                        },
                        {
                          "name": "name",
                          "paymentType": "paymentType",
                          "periodFrom": "periodFrom",
                          "periodTo": "periodTo",
                          "taxable": true,
                          "amount": "amount"
                        }
                      ]
                    }
                  ]
                },
                {
                  "employeeId": "x",
                  "employeeName": "employeeName",
                  "periodBreakdowns": [
                    {
                      "period": "period",
                      "periodFrom": "periodFrom",
                      "periodTo": "periodTo",
                      "gross": "gross",
                      "taxableGross": "taxableGross",
                      "nonTaxableAdditions": "nonTaxableAdditions",
                      "incomeTax": "incomeTax",
                      "employeeContributions": "employeeContributions",
                      "employerContributions": "employerContributions",
                      "postTaxDeductions": "postTaxDeductions",
                      "net": "net",
                      "items": [
                        {
                          "name": "name",
                          "paymentType": "paymentType",
                          "periodFrom": "periodFrom",
                          "periodTo": "periodTo",
                          "taxable": true,
                          "amount": "amount"
                        },
                        {
                          "name": "name",
                          "paymentType": "paymentType",
                          "periodFrom": "periodFrom",
                          "periodTo": "periodTo",
                          "taxable": true,
                          "amount": "amount"
                        }
                      ]
                    },
                    {
                      "period": "period",
                      "periodFrom": "periodFrom",
                      "periodTo": "periodTo",
                      "gross": "gross",
                      "taxableGross": "taxableGross",
                      "nonTaxableAdditions": "nonTaxableAdditions",
                      "incomeTax": "incomeTax",
                      "employeeContributions": "employeeContributions",
                      "employerContributions": "employerContributions",
                      "postTaxDeductions": "postTaxDeductions",
                      "net": "net",
                      "items": [
                        {
                          "name": "name",
                          "paymentType": "paymentType",
                          "periodFrom": "periodFrom",
                          "periodTo": "periodTo",
                          "taxable": true,
                          "amount": "amount"
                        },
                        {
                          "name": "name",
                          "paymentType": "paymentType",
                          "periodFrom": "periodFrom",
                          "periodTo": "periodTo",
                          "taxable": true,
                          "amount": "amount"
                        }
                      ]
                    }
                  ]
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v1/payroll/runs/payslip-pdf")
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

        var response = await Client.Payroll.RunsPayslipPdfAsync(
            new RunsPayslipPdfPayrollRequest
            {
                RunId = "x",
                EmployeeId = null,
                Locale = null,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string requestJson = """
            {
              "runId": "runId"
            }
            """;

        const string mockResponse = """
            {
              "fileName": "fileName",
              "contentType": "application/pdf",
              "data": "data",
              "status": "draft",
              "employeeCount": 1000000,
              "pages": [
                {
                  "employeeId": "employeeId",
                  "employeeName": "employeeName",
                  "periodBreakdowns": [
                    {
                      "period": "period",
                      "periodFrom": "periodFrom",
                      "periodTo": "periodTo",
                      "gross": "gross",
                      "taxableGross": "taxableGross",
                      "nonTaxableAdditions": "nonTaxableAdditions",
                      "incomeTax": "incomeTax",
                      "employeeContributions": "employeeContributions",
                      "employerContributions": "employerContributions",
                      "postTaxDeductions": "postTaxDeductions",
                      "net": "net",
                      "items": [
                        {
                          "name": "name",
                          "taxable": true,
                          "amount": "amount"
                        }
                      ]
                    }
                  ]
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v1/payroll/runs/payslip-pdf")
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

        var response = await Client.Payroll.RunsPayslipPdfAsync(
            new RunsPayslipPdfPayrollRequest { RunId = "runId" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
