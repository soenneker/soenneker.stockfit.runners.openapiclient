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
}
