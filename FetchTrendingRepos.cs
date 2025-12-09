using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;

namespace Trending_Repos;

public static class TrendingRepoFetcher
{
    public static async Task FetchTrendingRepos(string duration, int limit)
{
    string dateQuery = duration switch
    {
        "daily" or "day" => ">=" + DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd"),
        "week"           => ">=" + DateTime.UtcNow.AddDays(-7).ToString("yyyy-MM-dd"),
        "month"          => ">=" + DateTime.UtcNow.AddMonths(-1).ToString("yyyy-MM-dd"),
        "year"           => ">=" + DateTime.UtcNow.AddYears(-1).ToString("yyyy-MM-dd"),
        _ => throw new ArgumentException("Invalid duration")
    };

    string url = $"https://api.github.com/search/repositories?q=created:{dateQuery}&sort=stars&order=desc&per_page=100";

    HttpResponseMessage response;
    try
    {
        response = await GitHubClient.GetAsync(url);
    }
    catch
    {
        Console.WriteLine("Network error – check your connection.");
        return;
    }

    if (!response.IsSuccessStatusCode)
    {
        Console.WriteLine(response.StatusCode == System.Net.HttpStatusCode.Forbidden
            ? "GitHub rate limit exceeded – try again later."
            : $"GitHub API error: {(int)response.StatusCode}");
        return;
    }

    string json = await response.Content.ReadAsStringAsync();
    var result = JsonSerializer.Deserialize<GitHubSearchResponse>(json);

    if (result == null || result.Items.Length == 0)
    {
        Console.WriteLine("No repositories found for this period.");
        return;
    }

    var repos = result.Items.Take(limit).ToArray();

    string title = duration switch
    {
        "daily" or "day" => "today",
        "week" => "this week",
        "month" => "this month",
        "year" => "this year",
        _ => duration
    };

    Console.WriteLine($"Top {repos.Length} trending repositories {title}\n");

    for (int i = 0; i < repos.Length; i++)
    {
        var r = repos[i];
        string rank = (i + 1).ToString().PadLeft(2);
        string stars = r.Stars >= 1000 ? $"{r.Stars / 1000.0:F1}k" : r.Stars.ToString();
        string desc = string.IsNullOrWhiteSpace(r.Description) ? "(No description)" : r.Description;
        if (desc.Length > 80) desc = desc[..77] + "...";

        string lang = r.Language ?? "Unknown";
        string color = LanguageColors.GetColor(r.Language);

        Console.WriteLine($" {rank}  {r.FullName.PadRight(35)}  " +
                         $"{color}{LanguageColors.Dot} {lang}{LanguageColors.Reset}".PadRight(20) +
                         $" {stars} ★".PadLeft(8));

        Console.WriteLine($"     {desc}\n");
    }

    Console.WriteLine($"Fetched from GitHub • {DateTime.Now:HH:mm}");
}
}
