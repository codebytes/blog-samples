using System;
using System.Text.Json;

namespace Codebytes.JsonFeed
{
    public static class JsonFeedReader
    {
        private static readonly JsonSerializerOptions s_options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        };

        public static JsonFeed Parse(string json) =>
            JsonSerializer.Deserialize<JsonFeed>(json, s_options)
                ?? throw new FormatException("The document is not a JSON Feed.");

        public static T? GetExtension<T>(this JsonFeedItem item, string name)
        {
            if (item.Extensions is null || !item.Extensions.TryGetValue(name, out JsonElement value))
            {
                return default;
            }

            return value.Deserialize<T>(s_options);
        }
    }
}
