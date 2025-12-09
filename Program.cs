// Program.cs
using System.Net.Http.Headers;

if (args.Length == 0 || args.Contains("--help") || args.Contains("-h"))
{
    PrintHelp();
    return;
}

// Default values
string duration = "week";
int limit = 10;

for (int i = 0; i < args.Length; i++)
{
    if (args[i] == "--duration" && i + 1 < args.Length)
    {
        duration = args[++i].ToLower();
    }
    else if (args[i] == "--limit" && i + 1 < args.Length)
    {
        if (!int.TryParse(args[++i], out limit) || limit <= 0)
        {
            Console.WriteLine("Error: --limit must be a positive number.");
            return;
        }
    }
}

// Validate duration
if (!IsValidDuration(duration))
{
    Console.WriteLine($"Error: Invalid duration '{duration}'. Choose from: daily, week, month, year");
    return;
}

Console.WriteLine($"Fetching top {limit} trending repos ({duration}) ...\n");
await FetchTrendingRepos(duration, limit);
return;

static bool IsValidDuration(string d) =>
    d is "daily" or "day" or "week" or "month" or "year";

static async Task FetchTrendingRepos(string duration, int limit)
{
    
    await Trending_Repos.TrendingRepoFetcher.FetchTrendingRepos(duration, limit);
    Console.WriteLine($"Duration: {duration}, Limit: {limit}");
}

static void PrintHelp()
{
    Console.WriteLine(@"trending-repos – See what's hot on GitHub right now

Usage:
  trending-repos [--duration <daily|week|month|year>] [--limit <n>]

Options:
  --duration   Time range (default: week)
               aliases: daily, day, week, month, year
  --limit      Number of repos to show (default: 10)

Examples:
  trending-repos
  trending-repos --duration day --limit 5
  trending-repos --duration month
  trending-repos --help");
}