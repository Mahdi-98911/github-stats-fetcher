using System;
using System.Collections.Generic;
using System.Text;

namespace GitHubStatsFetcher.Models
{
    internal class GitHubStats
    {
        public string? UserName { get; set; }
        public int? TotalRepository { get; set; }
        public int TotalStars { get; set; }
        public Dictionary<string, int> TopLanguages { get; set; } = new();

        public string? LastRepositoryName { get; set; }
        public DateTime? LastRepositoryUpdated { get; set; }
    }
}
