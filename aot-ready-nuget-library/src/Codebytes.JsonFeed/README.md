# Codebytes.JsonFeed

A small reader for [JSON Feed](https://www.jsonfeed.org/version/1.1/) documents.
Trim- and Native AOT-compatible on .NET 10 and later.

This is a sample for a blog post. It reads a subset of JSON Feed 1.1 and does
not validate the document: items the spec says to discard, such as one with no
`id`, are returned as they are.

```csharp
using Codebytes.JsonFeed;

JsonFeed feed = JsonFeedReader.Parse(json);

foreach (JsonFeedItem item in feed.ItemsMatching(IFeedItemFilter.Tagged("dotnet")))
{
    Console.WriteLine(item.Title);
}
```
