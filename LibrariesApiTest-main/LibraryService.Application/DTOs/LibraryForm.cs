using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace LibraryService.Application.DTOs
{
    public class LibraryForm
    {
        [JsonProperty("id")]
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonProperty("location")]
        [JsonPropertyName("location")]
        public string Location { get; set; }
    }
}
