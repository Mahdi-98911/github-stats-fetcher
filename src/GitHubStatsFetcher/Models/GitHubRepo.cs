using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace GitHubStatsFetcher.Models
{
    internal class GitHubRepo
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        [JsonPropertyName("stargazers_count")]
        public int Stars { get; set; }
        [JsonPropertyName("language")]
        public string? Language { get; set; }
        [JsonPropertyName("updated_at")]
        public DateTime? UpdateAt { get; set; }
        [JsonPropertyName("description")]
        public string? Description { get; set; }
    }

}
