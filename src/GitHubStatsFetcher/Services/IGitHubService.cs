using GitHubStatsFetcher.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GitHubStatsFetcher.Services
{
    internal interface IGitHubService
    {
        Task<GitHubStats> GetUserStatsAsync(string username);
    }
}
