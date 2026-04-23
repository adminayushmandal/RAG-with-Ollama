namespace RagDemo01.Models
{
    public class VectorModel
    {
        public long Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public long Price { get; set; }

        public string Description { get; set; } = string.Empty;

        public IEnumerable<float> Embeddings { get; private set; } = [];
        public VectorModel() { }
        public VectorModel(int id, string title, long price, string description, IEnumerable<float> embeddings)
        {
            Id = id;
            Title = title;
            Price = price;
            Description = description;
            Embeddings = embeddings;
        }
    }
}
