// Repo.cs
using System;
using System.Text.Json.Serialization;

namespace Trending_Repos
{
    public record GitHubSearchResponse(
        [property: JsonPropertyName("total_count")]
        int TotalCount,
        [property: JsonPropertyName("items")]
        Repository[] Items
    );

    public record Repository(
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("full_name")]
        string FullName,
        [property: JsonPropertyName("owner")] Owner Owner,
        [property: JsonPropertyName("description")]
        string? Description,
        [property: JsonPropertyName("stargazers_count")]
        int Stars,
        [property: JsonPropertyName("language")]
        string? Language,
        [property: JsonPropertyName("html_url")]
        string HtmlUrl,
        [property: JsonPropertyName("forks_count")]
        int Forks,
        [property: JsonPropertyName("created_at")]
        DateTime CreatedAt
    );

    public record Owner(
        [property: JsonPropertyName("login")] string Login
    );
}