using System.Net.Http.Headers;
namespace Trending_Repos;

public static class GitHubClient
{
    private static readonly HttpClient _client = new();

    static GitHubClient()
    {
        _client.DefaultRequestHeaders.UserAgent.Add(
            new ProductInfoHeaderValue("TrendingReposCLI", "1.0"));
        _client.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
    }

    public static Task<HttpResponseMessage> GetAsync(string url) =>
        _client.GetAsync(url);
}