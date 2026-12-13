using System.Text.Json.Serialization;

namespace Codebytes.JsonFeed;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower)]
[JsonSerializable(typeof(JsonFeed))]
internal sealed partial class JsonFeedJsonContext : JsonSerializerContext;
