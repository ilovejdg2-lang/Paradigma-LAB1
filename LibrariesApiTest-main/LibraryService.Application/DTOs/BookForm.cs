using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace LibraryService.Application.DTOs
{
    public class BookForm
    {
        [JsonProperty("id")]
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonProperty("category")]
        [JsonPropertyName("category")]
        public string Category { get; set; }

        [JsonProperty("libraryId")]
        [JsonPropertyName("libraryId")]
        public int LibraryId { get; set; }
    }
}
