using System.Text.Json.Serialization;
using Codebytes.JsonFeed;

const string json = """
    {
      "version": "https://jsonfeed.org/version/1.1",
      "title": "Chris Ayers",
      "home_page_url": "https://chris-ayers.com/",
      "items": [
        {
          "id": "1",
          "title": "Building an AOT-ready NuGet library in C# 15",
          "content_text": "Make a multi-targeted library work under trimming and Native AOT.",
          "date_published": "2026-12-14T00:00:00-05:00",
          "tags": ["dotnet", "NuGet"],
          "_blog": { "reading_minutes": 12 }
        },
        {
          "id": "2",
          "title": "Clearing NuGet Caches",
          "content_text": "Where NuGet keeps its caches and how to clear them.",
          "date_published": "2021-07-05T20:29:11+00:00",
          "tags": ["CLI"]
        }
      ]
    }
    """;

JsonFeed feed = JsonFeedReader.Parse(json);
Console.WriteLine($"{feed.Title}: {feed.Items.Count} items");

List<JsonFeedItem> matches = [.. feed.ItemsMatching(IFeedItemFilter.Tagged("nuget"))];

foreach (JsonFeedItem item in matches)
{
    BlogExtension? blog = item.GetExtension("_blog", SmokeJsonContext.Default.BlogExtension);
    Console.WriteLine($"{item.DatePublished:yyyy-MM-dd} {item.Title} ({blog?.ReadingMinutes} min)");
}

// A smoke test that can't fail proves nothing: check the filter and the extension.
if (feed.Items.Count != 2
    || matches is not [{ Id: "1" } only]
    || only.GetExtension("_blog", SmokeJsonContext.Default.BlogExtension) is not { ReadingMinutes: 12 })
{
    Console.Error.WriteLine("FAIL: expected exactly item 1 with a 12 minute reading time.");
    return 1;
}

return 0;

internal sealed record BlogExtension(int ReadingMinutes);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower)]
[JsonSerializable(typeof(BlogExtension))]
internal sealed partial class SmokeJsonContext : JsonSerializerContext;
