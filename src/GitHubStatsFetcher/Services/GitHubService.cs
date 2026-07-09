using GitHubStatsFetcher.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GitHubStatsFetcher.Services
{
    internal class GitHubService : IGitHubService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        
        public GitHubService(HttpClient httpClient , IConfiguration configuration)
        {
            _configuration = configuration;
            _httpClient = httpClient;

            TokenCheck();
        }
        
        private void TokenCheck()
        {
            string token = _configuration["GitHub:Token"];
            if ( token == null)
            {
                return;
            }
            else
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<GitHubStats> GetUserStatsAsync(string username)
        {
            var githubstats = new GitHubStats();
            try
            {
                var response = await _httpClient.GetAsync($"users/{username}/repos?per_page=100");

                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                List<GitHubRepo> RepoContent = JsonSerializer.Deserialize<List<GitHubRepo>>(json, options);

                githubstats.UserName = username;
                githubstats.TotalRepository = RepoContent.Count;
                githubstats.TotalStars = RepoContent.Sum(p => p.Stars);
                githubstats.TopLanguages = RepoContent.Where(r => r.Language != null).GroupBy(r => r.Language!)                          
                    .OrderByDescending(g => g.Count())                 
                    .Take(3)                                           
                    .ToDictionary(
                        g => g.Key,
                        g => g.Count()


                    );
                var mostRecent = RepoContent.OrderByDescending(r => r.UpdateAt).FirstOrDefault();
                githubstats.LastRepositoryName = mostRecent?.Name;
                githubstats.LastRepositoryUpdated = mostRecent?.UpdateAt;

                return githubstats;
            }
            catch (HttpRequestException ex)
            {
               
                throw new Exception($"Failed to fetch data for user '{username}': {ex.Message}", ex);
            }
        }
    }
}
