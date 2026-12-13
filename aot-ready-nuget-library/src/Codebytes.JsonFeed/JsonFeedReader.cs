#if NET
using System.Diagnostics.CodeAnalysis;
#endif
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Codebytes.JsonFeed;

/// <summary>Reads JSON Feed documents.</summary>
public static class JsonFeedReader
{
    private static readonly JsonSerializerOptions s_reflectionOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
    };

    /// <summary>Parses a JSON Feed document.</summary>
    public static JsonFeed Parse(string json) =>
        JsonSerializer.Deserialize(json, JsonFeedJsonContext.Default.JsonFeed)
            ?? throw new FormatException("The document is not a JSON Feed.");

    /// <summary>
    /// Reads a publisher extension such as <c>_blog</c> with caller-supplied metadata.
    /// Safe for trimmed and Native AOT apps.
    /// </summary>
    public static T? GetExtension<T>(this JsonFeedItem item, string name, JsonTypeInfo<T> typeInfo) =>
        item.Extensions is not null && item.Extensions.TryGetValue(name, out JsonElement value)
            ? value.Deserialize(typeInfo)
            : default;

    /// <summary>Reads a publisher extension such as <c>_blog</c> with reflection.</summary>
#if NET
    [RequiresUnreferencedCode("Reflection-based JSON. Use the overload that takes a JsonTypeInfo<T>.")]
    [RequiresDynamicCode("Reflection-based JSON. Use the overload that takes a JsonTypeInfo<T>.")]
#endif
    public static T? GetExtension<T>(this JsonFeedItem item, string name) =>
        item.Extensions is not null && item.Extensions.TryGetValue(name, out JsonElement value)
            ? value.Deserialize<T>(s_reflectionOptions)
            : default;
}
