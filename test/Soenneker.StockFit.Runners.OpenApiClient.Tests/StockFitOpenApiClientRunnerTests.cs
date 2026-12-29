using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Soenneker.StockFit.Runners.OpenApiClient.Utils;

namespace Soenneker.StockFit.Runners.OpenApiClient.Tests;

public sealed class StockFitOpenApiClientRunnerTests
{
    [Test]
    public async Task SelectsAllEndpointsFromScalar()
    {
        const string html = """
            <script>Scalar.createApiReference('#docs', {"sources": [
              {"slug":"free","content":{"paths":{}}},
              {"slug":"all","content":{"paths":{"/api/company/details":{}}}}
            ]});</script>
            """;
        JsonObject document = StockFitSpecification.Extract(html);
        await Assert.That(document["paths"]!["/api/company/details"]).IsNotNull();
    }

    [Test]
    public async Task SeparatesQueuedJobsFromCompletedModels()
    {
        JsonObject document = StockFitSpecification.Extract("""
            {"paths":{"/api/company/economic-model":{"get":{"responses":{
              "200":{"content":{"application/json":{"schema":{"type":"object","properties":{"summary":{}}}}}},
              "202":{"content":{"application/json":{"schema":{"type":"object","properties":{"jobId":{}}}}}}
            }}}}}
            """);
        JsonNode responses = document["paths"]!["/api/company/economic-model"]!["get"]!["responses"]!;
        JsonNode ready = responses["200"]!["content"]!["application/json"]!["schema"]!;
        await Assert.That(ready["not"]!["required"]![1]!.GetValue<string>()).IsEqualTo("jobId");
    }
}
