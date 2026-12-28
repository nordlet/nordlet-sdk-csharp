using NordletApi;
using NordletApi.Test.Unit.MockServer;
using NordletApi.Test.Utils;
using NUnit.Framework;

namespace NordletApi.Test.Unit.MockServer.Declarations;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class HuKivaPreviewTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "period": "period"
            }
            """;

        const string mockResponse = """
            {
              "kind": "advance",
              "formId": "formId",
              "periodStart": "periodStart",
              "periodEnd": "periodEnd",
              "personnelPayments": "personnelPayments",
              "personnelReliefs": "personnelReliefs",
              "taxBase": "taxBase",
              "tax": "tax",
              "advancesPaid": "advancesPaid",
              "balancePayable": "balancePayable",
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
                    .WithPath("/v1/declarations/hu/kiva/preview")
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

        var response = await Client.Declarations.HuKivaPreviewAsync(
            new HuKivaPreviewDeclarationsRequest { Period = "period" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string requestJson = """
            {
              "period": "period"
            }
            """;

        const string mockResponse = """
            {
              "kind": "advance",
              "formId": "formId",
              "periodStart": "periodStart",
              "periodEnd": "periodEnd",
              "personnelPayments": "personnelPayments",
              "personnelReliefs": "personnelReliefs",
              "taxBase": "taxBase",
              "tax": "tax",
              "advancesPaid": "advancesPaid",
              "balancePayable": "balancePayable",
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
                    .WithPath("/v1/declarations/hu/kiva/preview")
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

        var response = await Client.Declarations.HuKivaPreviewAsync(
            new HuKivaPreviewDeclarationsRequest { Period = "period" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
