using Codebytes.JsonFeed;

JsonFeed feed = JsonFeedReader.Parse("""{ "version": "https://jsonfeed.org/version/1.1", "title": "Chris Ayers", "items": [] }""");
Console.WriteLine($"{feed.Title}: {feed.Items.Count} items");
