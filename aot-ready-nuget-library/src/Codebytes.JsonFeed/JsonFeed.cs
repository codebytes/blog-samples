using System.Text.Json;
using System.Text.Json.Serialization;

namespace Codebytes.JsonFeed;

/// <summary>A JSON Feed document (https://www.jsonfeed.org/version/1.1/).</summary>
public sealed class JsonFeed
{
    /// <summary>The URL of the JSON Feed version the document uses.</summary>
    public string Version { get; set; } = "";

    /// <summary>The name of the feed.</summary>
    public string Title { get; set; } = "";

    /// <summary>The URL of the site the feed describes.</summary>
    public string? HomePageUrl { get; set; }

    /// <summary>The URL of the feed itself.</summary>
    public string? FeedUrl { get; set; }

    /// <summary>The items in the feed.</summary>
    public List<JsonFeedItem> Items { get; set; } = [];

    /// <summary>Returns the items that <paramref name="filter"/> includes.</summary>
    public IEnumerable<JsonFeedItem> ItemsMatching(IFeedItemFilter filter)
    {
        foreach (JsonFeedItem item in Items)
        {
            if (filter.Include(item))
            {
                yield return item;
            }
        }
    }
}

/// <summary>One item in a JSON Feed.</summary>
public sealed class JsonFeedItem
{
    /// <summary>The unique, stable identifier of the item.</summary>
    public string Id { get; set; } = "";

    /// <summary>The URL of the item.</summary>
    public string? Url { get; set; }

    /// <summary>The title of the item.</summary>
    public string? Title { get; set; }

    /// <summary>The plain-text content of the item.</summary>
    public string? ContentText { get; set; }

    /// <summary>When the item was published.</summary>
    public DateTimeOffset? DatePublished { get; set; }

    /// <summary>The tags on the item.</summary>
    public List<string> Tags { get; set; } = [];

    /// <summary>Everything else, including publisher extensions such as <c>_blog</c>.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Extensions { get; set; }
}
