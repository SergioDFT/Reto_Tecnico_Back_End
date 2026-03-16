using HtmlAgilityPack;
using RiskScreening.Application.DTOs;
using RiskScreening.Application.Interfaces;
using RiskScreening.Infrastructure.Scraping.Helpers;
using System.Net;

namespace RiskScreening.Infrastructure.Services;

public class ScreeningService : IScreeningService
{
    private readonly HttpClient _httpClient;

    public ScreeningService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ScreeningSearchResponseDto> SearchAsync(string searchTerm)
    {
        var responseDto = new ScreeningSearchResponseDto();

        var url = $"https://offshoreleaks.icij.org/search?q={Uri.EscapeDataString(searchTerm)}";

        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.TryAddWithoutValidation("User-Agent",
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/122.0.0.0 Safari/537.36");
        request.Headers.TryAddWithoutValidation("Accept",
            "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,*/*;q=0.8");
        request.Headers.TryAddWithoutValidation("Accept-Language", "en-US,en;q=0.9");

        var response = await _httpClient.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();

        if (response.StatusCode == HttpStatusCode.Accepted)
        {
            throw new InvalidOperationException(
                $"AWS_WAF_202_BODY::{body}");
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                $"HTTP_{(int)response.StatusCode}_BODY::{body}");
        }

        var htmlDoc = new HtmlDocument();
        htmlDoc.LoadHtml(body);

        var rows = htmlDoc.DocumentNode.SelectNodes("//table//tr[td]");

        if (rows == null || rows.Count == 0)
            return responseDto;

        foreach (var row in rows)
        {
            var columns = row.SelectNodes("./td");
            if (columns == null || columns.Count < 4)
                continue;

            var entityName = HtmlHelper.Clean(columns[0].InnerText);
            var jurisdiction = HtmlHelper.Clean(columns[1].InnerText);
            var linkedTo = HtmlHelper.Clean(columns[2].InnerText);
            var dataFrom = HtmlHelper.Clean(columns[3].InnerText);

            if (string.IsNullOrWhiteSpace(entityName))
                continue;

            responseDto.Data.Add(new ScreeningItemDto
            {
                EntityName = entityName,
                Jurisdiction = string.IsNullOrWhiteSpace(jurisdiction) ? null : jurisdiction,
                LinkedTo = string.IsNullOrWhiteSpace(linkedTo) ? null : linkedTo,
                DataFrom = string.IsNullOrWhiteSpace(dataFrom) ? null : dataFrom
            });
        }

        responseDto.Hits = responseDto.Data.Count;
        return responseDto;
    }
}