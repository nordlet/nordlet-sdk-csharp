using NordletApi;
using NordletApi.Test.Unit.MockServer;
using NordletApi.Test.Utils;
using NUnit.Framework;

namespace NordletApi.Test.Unit.MockServer.Declarations;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class HuTerminationCertificatesTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "employeeId": "x"
            }
            """;

        const string mockResponse = """
            {
              "issuedOn": "issuedOn",
              "taxYear": 1000000,
              "terminationDate": "2023-01-15",
              "terminationType": "employer_notice",
              "terminationGroundLabel": "terminationGroundLabel",
              "foglalkoztatasiIgazolas": {
                "employer": {
                  "name": "name",
                  "taxNumber": "taxNumber",
                  "address": "address"
                },
                "employee": {
                  "name": "name",
                  "birthDate": "2023-01-15",
                  "taxId": "taxId",
                  "socialSecurityNumber": "socialSecurityNumber",
                  "address": "address"
                },
                "employment": {
                  "contractNo": "contractNo",
                  "employmentCode": "employmentCode",
                  "positionTitle": "positionTitle",
                  "feor": "feor",
                  "weeklyHours": "weeklyHours",
                  "startDate": "2023-01-15",
                  "endDate": "2023-01-15",
                  "calendarDaysDuration": 1000000
                },
                "priorFourQuarters": [
                  {
                    "quarter": "quarter",
                    "contributionBase": "contributionBase",
                    "insuredMonths": 1000000
                  },
                  {
                    "quarter": "quarter",
                    "contributionBase": "contributionBase",
                    "insuredMonths": 1000000
                  }
                ],
                "priorFourQuartersTotalBase": "priorFourQuartersTotalBase",
                "priorFourQuartersInsuredMonths": 1000000,
                "paternityLeaveDays": 1000000,
                "parentalLeaveDays": 1000000,
                "unpaidLeaveOver30Days": 1000000,
                "ytdSummary": {
                  "taxYear": 1000000,
                  "grossIncome": "grossIncome",
                  "withheldSzja": "withheldSzja",
                  "contributionBase": "contributionBase",
                  "withheldTb": "withheldTb",
                  "familyContributionRelief": "familyContributionRelief",
                  "payableTb": "payableTb"
                }
              },
              "navAdatlap": {
                "taxYear": 1000000,
                "combinedTaxBase": "combinedTaxBase",
                "wageIncome": "wageIncome",
                "otherDependentIncome": "otherDependentIncome",
                "allowances": {
                  "allowances": "allowances"
                },
                "totalAllowances": "totalAllowances",
                "taxBase": "taxBase",
                "withheldSzja": "withheldSzja"
              },
              "szabadsagElszamolas": {
                "years": [
                  {
                    "year": 1000000,
                    "fullYearEntitledDays": 1000000,
                    "proRatedEntitledDays": 1.1,
                    "usedDays": "usedDays",
                    "remainingDays": "remainingDays",
                    "source": "leave_balance"
                  },
                  {
                    "year": 1000000,
                    "fullYearEntitledDays": 1000000,
                    "proRatedEntitledDays": 1.1,
                    "usedDays": "usedDays",
                    "remainingDays": "remainingDays",
                    "source": "leave_balance"
                  }
                ],
                "totalRemainingDays": "totalRemainingDays"
              },
              "jarulekIgazolas": {
                "taxYear": 1000000,
                "periods": [
                  {
                    "from": "from",
                    "to": "to",
                    "contributionBase": "contributionBase",
                    "contributionWithheld": "contributionWithheld",
                    "familyContributionRelief": "familyContributionRelief",
                    "contributionPayable": "contributionPayable"
                  },
                  {
                    "from": "from",
                    "to": "to",
                    "contributionBase": "contributionBase",
                    "contributionWithheld": "contributionWithheld",
                    "familyContributionRelief": "familyContributionRelief",
                    "contributionPayable": "contributionPayable"
                  }
                ],
                "totalContributionBase": "totalContributionBase",
                "totalContributionWithheld": "totalContributionWithheld",
                "totalFamilyContributionRelief": "totalFamilyContributionRelief",
                "totalContributionPayable": "totalContributionPayable"
              },
              "letiltasiIgazolas": {
                "hasGarnishments": true,
                "items": [
                  {
                    "creditor": "creditor",
                    "caseNumber": "caseNumber",
                    "monthlyAmount": "monthlyAmount",
                    "remainingAmount": "remainingAmount"
                  },
                  {
                    "creditor": "creditor",
                    "caseNumber": "caseNumber",
                    "monthlyAmount": "monthlyAmount",
                    "remainingAmount": "remainingAmount"
                  }
                ],
                "declaration": "declaration"
              },
              "html": "html",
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
                    .WithPath("/v1/declarations/hu/termination/certificates")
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

        var response = await Client.Declarations.HuTerminationCertificatesAsync(
            new HuTerminationCertificatesDeclarationsRequest
            {
                EmployeeId = "x",
                TerminationDate = null,
                TerminationType = null,
                TaxYear = null,
                ChildrenUnder16 = null,
                DisabledChildren = null,
                PaternityLeaveDays = null,
                ParentalLeaveDays = null,
                UnpaidLeaveOver30Days = null,
                Garnishments = null,
                IncludeHtml = null,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string requestJson = """
            {
              "employeeId": "employeeId"
            }
            """;

        const string mockResponse = """
            {
              "issuedOn": "issuedOn",
              "taxYear": 1000000,
              "terminationDate": "2026-07-01",
              "terminationType": "employer_notice",
              "terminationGroundLabel": "terminationGroundLabel",
              "foglalkoztatasiIgazolas": {
                "employer": {
                  "name": "name",
                  "taxNumber": "taxNumber",
                  "address": "address"
                },
                "employee": {
                  "name": "name",
                  "birthDate": "2026-07-01",
                  "taxId": "taxId",
                  "socialSecurityNumber": "socialSecurityNumber",
                  "address": "address"
                },
                "employment": {
                  "contractNo": "contractNo",
                  "employmentCode": "employmentCode",
                  "positionTitle": "positionTitle",
                  "feor": "feor",
                  "weeklyHours": "weeklyHours",
                  "startDate": "2026-07-01",
                  "endDate": "2026-07-01",
                  "calendarDaysDuration": 1000000
                },
                "priorFourQuarters": [
                  {
                    "quarter": "quarter",
                    "contributionBase": "contributionBase",
                    "insuredMonths": 1000000
                  }
                ],
                "priorFourQuartersTotalBase": "priorFourQuartersTotalBase",
                "priorFourQuartersInsuredMonths": 1000000,
                "paternityLeaveDays": 1000000,
                "parentalLeaveDays": 1000000,
                "unpaidLeaveOver30Days": 1000000,
                "ytdSummary": {
                  "taxYear": 1000000,
                  "grossIncome": "grossIncome",
                  "withheldSzja": "withheldSzja",
                  "contributionBase": "contributionBase",
                  "withheldTb": "withheldTb",
                  "familyContributionRelief": "familyContributionRelief",
                  "payableTb": "payableTb"
                }
              },
              "navAdatlap": {
                "taxYear": 1000000,
                "combinedTaxBase": "combinedTaxBase",
                "wageIncome": "wageIncome",
                "otherDependentIncome": "otherDependentIncome",
                "allowances": {
                  "key": "value"
                },
                "totalAllowances": "totalAllowances",
                "taxBase": "taxBase",
                "withheldSzja": "withheldSzja"
              },
              "szabadsagElszamolas": {
                "years": [
                  {
                    "year": 1000000,
                    "fullYearEntitledDays": 1000000,
                    "proRatedEntitledDays": 1.1,
                    "usedDays": "usedDays",
                    "remainingDays": "remainingDays",
                    "source": "leave_balance"
                  }
                ],
                "totalRemainingDays": "totalRemainingDays"
              },
              "jarulekIgazolas": {
                "taxYear": 1000000,
                "periods": [
                  {
                    "from": "from",
                    "to": "to",
                    "contributionBase": "contributionBase",
                    "contributionWithheld": "contributionWithheld",
                    "familyContributionRelief": "familyContributionRelief",
                    "contributionPayable": "contributionPayable"
                  }
                ],
                "totalContributionBase": "totalContributionBase",
                "totalContributionWithheld": "totalContributionWithheld",
                "totalFamilyContributionRelief": "totalFamilyContributionRelief",
                "totalContributionPayable": "totalContributionPayable"
              },
              "letiltasiIgazolas": {
                "hasGarnishments": true,
                "items": [
                  {
                    "creditor": "creditor"
                  }
                ],
                "declaration": "declaration"
              },
              "html": "html",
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
                    .WithPath("/v1/declarations/hu/termination/certificates")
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

        var response = await Client.Declarations.HuTerminationCertificatesAsync(
            new HuTerminationCertificatesDeclarationsRequest { EmployeeId = "employeeId" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
