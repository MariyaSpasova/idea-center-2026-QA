using System.Text.Json.Serialization;

namespace TestProject1.Models
{
    internal class ideaDTO
    {
        [JsonPropertyName("tite")]
        public string? Title { get; set; }

        [JsonPropertyName("descripton")]
        public string? Description { get; set; }

        [JsonPropertyName("url")]
        public string? Url { get; set; }
    }
}
