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
                  "teaorCode": "teaorCode",
                  "address": "address",
                  "predecessor": {
                    "name": "name",
                    "address": "address",
                    "taxNumber": "taxNumber",
                    "periodFrom": "periodFrom",
                    "periodTo": "periodTo",
                    "relationshipType": "relationshipType"
                  }
                },
                "employee": {
                  "name": "name",
                  "birthName": "birthName",
                  "birthPlace": "birthPlace",
                  "birthDate": "2023-01-15",
                  "motherName": "motherName",
                  "taxId": "taxId",
                  "socialSecurityNumber": "socialSecurityNumber",
                  "address": "address"
                },
                "employment": {
                  "contractNo": "contractNo",
                  "contractType": "permanent",
                  "employmentTypeLabel": "employmentTypeLabel",
                  "employmentCode": "employmentCode",
                  "positionTitle": "positionTitle",
                  "feor": "feor",
                  "weeklyHours": "weeklyHours",
                  "startDate": "2023-01-15",
                  "endDate": "2023-01-15",
                  "calendarDaysDuration": 1000000
                },
                "priorFourQuartersStart": "priorFourQuartersStart",
                "priorFourQuarters": [
                  {
                    "quarter": "quarter",
                    "contributionBase": "contributionBase",
                    "insuredMonths": 1.1
                  },
                  {
                    "quarter": "quarter",
                    "contributionBase": "contributionBase",
                    "insuredMonths": 1.1
                  }
                ],
                "priorFourQuartersTotalBase": "priorFourQuartersTotalBase",
                "priorFourQuartersInsuredMonths": 1.1,
                "terminationRemuneration": {
                  "baseWage": "baseWage",
                  "absenceFee": "absenceFee",
                  "otherEntitlements": [
                    {
                      "label": "label",
                      "amount": "amount"
                    },
                    {
                      "label": "label",
                      "amount": "amount"
                    }
                  ],
                  "severanceAmount": "severanceAmount"
                },
                "paternityLeaveDays": 1000000,
                "priorEmployerPaternityLeaveDays": 1000000,
                "parentalLeaveDays": 1000000,
                "priorEmployerParentalLeaveDays": 1000000,
                "tbPayerSite": true,
                "tbPayerBenefits": [
                  {
                    "kind": "kind",
                    "from": "from",
                    "to": "to"
                  },
                  {
                    "kind": "kind",
                    "from": "from",
                    "to": "to"
                  }
                ],
                "tbPayerDeclaration": "tbPayerDeclaration",
                "unpaidLeaveOver30Days": 1000000,
                "unpaidLeavePeriodsOver30Days": [
                  {
                    "from": "from",
                    "to": "to",
                    "ground": "ground"
                  },
                  {
                    "from": "from",
                    "to": "to",
                    "ground": "ground"
                  }
                ],
                "unpaidLeaveOver30Declaration": "unpaidLeaveOver30Declaration",
                "ytdSummary": {
                  "taxYear": 1000000,
                  "insurancePeriodStart": "insurancePeriodStart",
                  "insurancePeriodEnd": "insurancePeriodEnd",
                  "grossIncome": "grossIncome",
                  "withheldSzja": "withheldSzja",
                  "contributionBase": "contributionBase",
                  "withheldTb": "withheldTb",
                  "otherPeriodContributionBase": "otherPeriodContributionBase",
                  "otherPeriodWithheldTb": "otherPeriodWithheldTb",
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
                    "basis": "basis",
                    "startDate": "2023-01-15",
                    "monthlyAmount": "monthlyAmount",
                    "totalAwardedAmount": "totalAwardedAmount",
                    "deductedToDate": "2023-01-15",
                    "remainingAmount": "remainingAmount",
                    "beneficiaryBankAccount": "beneficiaryBankAccount"
                  },
                  {
                    "creditor": "creditor",
                    "caseNumber": "caseNumber",
                    "basis": "basis",
                    "startDate": "2023-01-15",
                    "monthlyAmount": "monthlyAmount",
                    "totalAwardedAmount": "totalAwardedAmount",
                    "deductedToDate": "2023-01-15",
                    "remainingAmount": "remainingAmount",
                    "beneficiaryBankAccount": "beneficiaryBankAccount"
                  }
                ],
                "declaration": "declaration"
              },
              "tartasiKotelezettsegAdatlap": {
                "hasObligations": true,
                "obligationCount": 1000000,
                "items": [
                  {
                    "decisionNumber": "decisionNumber",
                    "courtName": "courtName",
                    "beneficiary": "beneficiary",
                    "beneficiaryBankAccount": "beneficiaryBankAccount",
                    "monthlyAmount": "monthlyAmount",
                    "totalAwardedAmount": "totalAwardedAmount",
                    "deductedToDate": "2023-01-15",
                    "arrearsAmount": "arrearsAmount",
                    "startDate": "2023-01-15",
                    "notes": "notes"
                  },
                  {
                    "decisionNumber": "decisionNumber",
                    "courtName": "courtName",
                    "beneficiary": "beneficiary",
                    "beneficiaryBankAccount": "beneficiaryBankAccount",
                    "monthlyAmount": "monthlyAmount",
                    "totalAwardedAmount": "totalAwardedAmount",
                    "deductedToDate": "2023-01-15",
                    "arrearsAmount": "arrearsAmount",
                    "startDate": "2023-01-15",
                    "notes": "notes"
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
                SalaryChanges = null,
                EmployerTeaorCode = null,
                PredecessorEmployer = null,
                EmployeeDetails = null,
                TerminationWage = null,
                AbsenceFee = null,
                OtherEntitlements = null,
                SeveranceAmount = null,
                ChildrenUnder16 = null,
                DisabledChildren = null,
                PaternityLeaveDays = null,
                PriorEmployerPaternityLeaveDays = null,
                ParentalLeaveDays = null,
                PriorEmployerParentalLeaveDays = null,
                TbPayerSite = null,
                TbPayerBenefits = null,
                UnpaidLeaveOver30Days = null,
                UnpaidLeavePeriodsOver30Days = null,
                Garnishments = null,
                CourtMaintenanceObligations = null,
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
                  "teaorCode": "teaorCode",
                  "address": "address",
                  "predecessor": {
                    "name": "name"
                  }
                },
                "employee": {
                  "name": "name",
                  "birthName": "birthName",
                  "birthPlace": "birthPlace",
                  "birthDate": "2026-07-01",
                  "motherName": "motherName",
                  "taxId": "taxId",
                  "socialSecurityNumber": "socialSecurityNumber",
                  "address": "address"
                },
                "employment": {
                  "contractNo": "contractNo",
                  "contractType": "permanent",
                  "employmentTypeLabel": "employmentTypeLabel",
                  "employmentCode": "employmentCode",
                  "positionTitle": "positionTitle",
                  "feor": "feor",
                  "weeklyHours": "weeklyHours",
                  "startDate": "2026-07-01",
                  "endDate": "2026-07-01",
                  "calendarDaysDuration": 1000000
                },
                "priorFourQuartersStart": "priorFourQuartersStart",
                "priorFourQuarters": [
                  {
                    "quarter": "quarter",
                    "contributionBase": "contributionBase",
                    "insuredMonths": 1.1
                  }
                ],
                "priorFourQuartersTotalBase": "priorFourQuartersTotalBase",
                "priorFourQuartersInsuredMonths": 1.1,
                "terminationRemuneration": {
                  "baseWage": "baseWage",
                  "absenceFee": "absenceFee",
                  "otherEntitlements": [
                    {
                      "label": "label",
                      "amount": "amount"
                    }
                  ],
                  "severanceAmount": "severanceAmount"
                },
                "paternityLeaveDays": 1000000,
                "priorEmployerPaternityLeaveDays": 1000000,
                "parentalLeaveDays": 1000000,
                "priorEmployerParentalLeaveDays": 1000000,
                "tbPayerSite": true,
                "tbPayerBenefits": [
                  {
                    "kind": "kind",
                    "from": "from",
                    "to": "to"
                  }
                ],
                "tbPayerDeclaration": "tbPayerDeclaration",
                "unpaidLeaveOver30Days": 1000000,
                "unpaidLeavePeriodsOver30Days": [
                  {
                    "from": "from",
                    "to": "to"
                  }
                ],
                "unpaidLeaveOver30Declaration": "unpaidLeaveOver30Declaration",
                "ytdSummary": {
                  "taxYear": 1000000,
                  "insurancePeriodStart": "insurancePeriodStart",
                  "insurancePeriodEnd": "insurancePeriodEnd",
                  "grossIncome": "grossIncome",
                  "withheldSzja": "withheldSzja",
                  "contributionBase": "contributionBase",
                  "withheldTb": "withheldTb",
                  "otherPeriodContributionBase": "otherPeriodContributionBase",
                  "otherPeriodWithheldTb": "otherPeriodWithheldTb",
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
                    "creditor": "creditor",
                    "startDate": "2026-07-01",
                    "deductedToDate": "2026-07-01"
                  }
                ],
                "declaration": "declaration"
              },
              "tartasiKotelezettsegAdatlap": {
                "hasObligations": true,
                "obligationCount": 1000000,
                "items": [
                  {
                    "decisionNumber": "decisionNumber",
                    "beneficiary": "beneficiary",
                    "deductedToDate": "2026-07-01",
                    "startDate": "2026-07-01"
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
