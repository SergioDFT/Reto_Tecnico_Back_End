using HtmlAgilityPack;
using System.Net;

namespace RiskScreening.Infrastructure.Scraping.Helpers;

public static class HtmlHelper
{
    public static HtmlDocument Load(string html)
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(html);
        return doc;
    }

    public static string Clean(string? value)
    {
        return HtmlEntity.DeEntitize(WebUtility.HtmlDecode(value ?? string.Empty)).Trim();
    }
}