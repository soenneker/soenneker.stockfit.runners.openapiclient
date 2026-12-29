using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Soenneker.StockFit.Runners.OpenApiClient.Utils;

internal static class StockFitSpecification
{
    public static JsonObject Extract(string source)
    {
        JsonObject document = ReadDocument(source);
        SeparateQueuedJob(document, "/api/company/economic-model");
        SeparateQueuedJob(document, "/api/fund/exposure-model");
        return document;
    }

    // The completed model has no required fields, so a queued job would match both success responses.
    private static void SeparateQueuedJob(JsonObject document, string path)
    {
        JsonNode? responses = document["paths"]?[path]?["get"]?["responses"];
        JsonNode? ready = responses?["200"]?["content"]?["application/json"]?["schema"];
        JsonNode? queued = responses?["202"]?["content"]?["application/json"]?["schema"];
        if (ready?["properties"]?["summary"] == null || ready["required"] != null || queued?["properties"]?["jobId"] == null)
            return;

        ready["not"] ??= new JsonObject { ["type"] = "object", ["required"] = new JsonArray("status", "jobId", "message") };
    }

    // Scalar embeds overlapping tier-specific documents. The "all" source contains the complete API.
    private static JsonObject ReadDocument(string source)
    {
        if (source.AsSpan().TrimStart().StartsWith("{", StringComparison.Ordinal))
            return JsonNode.Parse(source)!.AsObject();

        int sources = source.IndexOf("\"sources\"", StringComparison.Ordinal);
        int start = sources < 0 ? -1 : source.IndexOf('[', sources);
        if (start >= 0)
        {
            var reader = new Utf8JsonReader(Encoding.UTF8.GetBytes(source[start..]));
            foreach (JsonNode? entry in JsonNode.Parse(ref reader)!.AsArray())
            {
                if (entry?["slug"]?.GetValue<string>() == "all" && entry["content"] is JsonObject document)
                    return document;
            }
        }

        throw new InvalidDataException("Could not locate the full StockFit OpenAPI document in the Scalar sources.");
    }
}
