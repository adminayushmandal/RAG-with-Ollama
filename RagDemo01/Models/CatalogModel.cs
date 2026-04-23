using Newtonsoft.Json;

namespace RagDemo01.Models
{
    public class Products
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; } = string.Empty;

        [JsonProperty("slug")]
        public string Slug { get; set; } = string.Empty;

        [JsonProperty("price")]
        public long Price { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; } = string.Empty;

        [JsonProperty("category")]
        public Category Category { get; set; } = null!;

        [JsonProperty("images")]
        public Uri[] Images { get; set; } = Array.Empty<Uri>();

        [JsonProperty("creationAt")]
        public DateTimeOffset CreationAt { get; set; }

        [JsonProperty("updatedAt")]
        public DateTimeOffset UpdatedAt { get; set; }
    }

    public class Category
    {
        [JsonProperty("id")]
        public long Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;

        [JsonProperty("slug")]
        public string Slug { get; set; } = string.Empty;

        [JsonProperty("image")]
        public Uri Image { get; set; } = null!;

        [JsonProperty("creationAt")]
        public DateTimeOffset CreationAt { get; set; }

        [JsonProperty("updatedAt")]
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
