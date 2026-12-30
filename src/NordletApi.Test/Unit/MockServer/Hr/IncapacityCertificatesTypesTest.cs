using NordletApi;
using NordletApi.Test.Unit.MockServer;
using NordletApi.Test.Utils;
using NUnit.Framework;

namespace NordletApi.Test.Unit.MockServer.Hr;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class IncapacityCertificatesTypesTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {}
            """;

        const string mockResponse = """
            {
              "countryCode": "countryCode",
              "types": [
                {
                  "code": "code",
                  "label": "label",
                  "employerPayRate": "employerPayRate",
                  "reportingCode": "reportingCode",
                  "reducesInsuredMonths": true
                },
                {
                  "code": "code",
                  "label": "label",
                  "employerPayRate": "employerPayRate",
                  "reportingCode": "reportingCode",
                  "reducesInsuredMonths": true
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v1/hr/incapacity-certificates/types")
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

        var response = await Client.Hr.IncapacityCertificatesTypesAsync(
            new IncapacityCertificatesTypesHrRequest()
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
              "countryCode": "countryCode",
              "types": [
                {
                  "code": "code",
                  "label": "label",
                  "employerPayRate": "employerPayRate",
                  "reportingCode": "reportingCode",
                  "reducesInsuredMonths": true
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v1/hr/incapacity-certificates/types")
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

        var response = await Client.Hr.IncapacityCertificatesTypesAsync(
            new IncapacityCertificatesTypesHrRequest()
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
