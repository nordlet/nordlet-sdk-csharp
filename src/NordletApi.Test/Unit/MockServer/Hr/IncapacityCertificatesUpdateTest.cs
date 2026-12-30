using NordletApi;
using NordletApi.Test.Unit.MockServer;
using NordletApi.Test.Utils;
using NUnit.Framework;

namespace NordletApi.Test.Unit.MockServer.Hr;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class IncapacityCertificatesUpdateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "id": "x"
            }
            """;

        const string mockResponse = """
            {
              "id": "x",
              "employeeId": "x",
              "series": "series",
              "number": "number",
              "fromDate": "2023-01-15",
              "toDate": "2023-01-15",
              "type": "type",
              "reason": "reason",
              "notes": "notes",
              "referenceBaseOverride": "referenceBaseOverride",
              "subrogation": true,
              "stateBenefitAmount": "stateBenefitAmount",
              "priorLinkedCertId": "priorLinkedCertId"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v1/hr/incapacity-certificates/update")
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

        var response = await Client.Hr.IncapacityCertificatesUpdateAsync(
            new IncapacityCertificatesUpdateHrRequest
            {
                Id = "x",
                Series = null,
                Number = null,
                FromDate = null,
                ToDate = null,
                Type = null,
                Reason = null,
                Notes = null,
                ReferenceBaseOverride = null,
                Subrogation = null,
                StateBenefitAmount = null,
                PriorLinkedCertId = null,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string requestJson = """
            {
              "id": "id"
            }
            """;

        const string mockResponse = """
            {
              "id": "id",
              "employeeId": "employeeId",
              "series": "series",
              "number": "number",
              "fromDate": "2026-07-01",
              "toDate": "2026-07-01",
              "type": "type",
              "reason": "reason",
              "notes": "notes",
              "referenceBaseOverride": "referenceBaseOverride",
              "subrogation": true,
              "stateBenefitAmount": "stateBenefitAmount",
              "priorLinkedCertId": "priorLinkedCertId"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v1/hr/incapacity-certificates/update")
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

        var response = await Client.Hr.IncapacityCertificatesUpdateAsync(
            new IncapacityCertificatesUpdateHrRequest { Id = "id" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
