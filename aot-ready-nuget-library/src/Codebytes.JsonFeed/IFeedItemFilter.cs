namespace Codebytes.JsonFeed;

/// <summary>Decides which feed items to keep.</summary>
public interface IFeedItemFilter
{
    /// <summary>Returns <see langword="true"/> to keep <paramref name="item"/>.</summary>
    bool Include(JsonFeedItem item);

    /// <summary>Keeps items that carry any of <paramref name="tags"/>, ignoring case.</summary>
    static IFeedItemFilter Tagged(params string[] tags) => new TagFilter(tags);

    /// <summary>Keeps items published on or after <paramref name="cutoff"/>.</summary>
    static IFeedItemFilter Since(DateTimeOffset cutoff) => new SinceFilter(cutoff);
}

internal sealed class TagFilter(string[] tags) : IFeedItemFilter
{
    private readonly HashSet<string> _tags = [with(StringComparer.OrdinalIgnoreCase), .. tags];

    public bool Include(JsonFeedItem item) => _tags.Overlaps(item.Tags);
}

internal sealed class SinceFilter(DateTimeOffset cutoff) : IFeedItemFilter
{
    public bool Include(JsonFeedItem item) => item.DatePublished >= cutoff;
}
