using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Codebytes.JsonFeed
{
    public sealed class JsonFeed
    {
        public string Version { get; set; } = "";
        public string Title { get; set; } = "";
        public string? HomePageUrl { get; set; }
        public string? FeedUrl { get; set; }
        public List<JsonFeedItem> Items { get; set; } = new List<JsonFeedItem>();
    }

    public sealed class JsonFeedItem
    {
        public string Id { get; set; } = "";
        public string? Url { get; set; }
        public string? Title { get; set; }
        public string? ContentText { get; set; }
        public DateTimeOffset? DatePublished { get; set; }
        public List<string> Tags { get; set; } = new List<string>();

        [JsonExtensionData]
        public Dictionary<string, JsonElement>? Extensions { get; set; }
    }
}
