using GitHubStatsFetcher.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);
builder.Configuration.AddJsonFile(
    Path.Combine(AppContext.BaseDirectory , "appsettings.Development.json"),
    optional: false,
    reloadOnChange: true
);
builder.Services.AddHttpClient<IGitHubService, GitHubService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["GitHub:BaseUrl"]
        ?? throw new InvalidOperationException("GitHub:BaseUrl is not configured"));
    client.DefaultRequestHeaders.Add("User-Agent", "GitHubStatsFetcher");
});
string username = string.Empty;

if(args.Length > 0)
{
    username = args[0];
}
else
{
    Console.WriteLine("You have to enter a username!");
    return;
}

var host = builder.Build();
var githubService = host.Services.GetRequiredService<IGitHubService>();
try
{
    var gitHubStats = await githubService.GetUserStatsAsync(username);
    Console.WriteLine($"GitHub Stats for: {username}");
    Console.WriteLine($"─────────────────────────────");
    Console.WriteLine($"Public Repositories : {gitHubStats.TotalRepository}");
    Console.WriteLine($"Total Stars         : {gitHubStats.TotalStars}");
    Console.WriteLine($"Top Languages       : {string.Join(",", gitHubStats.TopLanguages.Select(l => $"{l.Key} ({l.Value})"))}");
    Console.WriteLine($"Most Recent Repo    : {gitHubStats.LastRepositoryName} {gitHubStats.LastRepositoryUpdated}");
}
catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
{
    Console.WriteLine($"{username} doesn't exist");
}
catch (HttpRequestException)
{
    throw;
}



