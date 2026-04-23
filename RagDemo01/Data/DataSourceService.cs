using Newtonsoft.Json;
using OllamaSharp;
using RagDemo01.Models;
using System.Numerics.Tensors;

namespace RagDemo01.Data
{
    internal sealed class DataSourceService
    {
        private static string datasourcePath = Path.Combine(Environment.CurrentDirectory, "Data", "datasource.json");

        public static string GetSerializedDataSource()
        {
            try
            {
                if (!File.Exists(datasourcePath))
                {
                    throw new FileNotFoundException("The datasource.json file was not found.");
                }
                var datasourceJson = File.ReadAllText(datasourcePath);
                return datasourceJson;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while reading the datasource: {ex.Message}");
                throw;
            }
        }

        public static IEnumerable<Products> GetParsedProducts()
        {
            if (!File.Exists(datasourcePath))
            {
                throw new FileNotFoundException("The datasource.json file was not found.");
            }
            var datasourceJson = File.ReadAllText(datasourcePath);

            return JsonConvert.DeserializeObject<IEnumerable<Products>>(datasourceJson) ?? [];
        }

        public static async Task<IEnumerable<VectorModel>> GetEmbeddedDataSourceAsync(OllamaApiClient embedding)
        {
            if (!File.Exists(datasourcePath))
            {
                throw new FileNotFoundException("The datasource.json file was not found.");
            }
            var datasourceJson = File.ReadAllText(datasourcePath);
            var products = JsonConvert.DeserializeObject<IEnumerable<Products>>(datasourceJson) ?? [];

            List<VectorModel> vectorModels = [];

            for (int i = 0; i < products.Count(); i++)
            {
                var row = products.ElementAt(i);
                var embeddingResult = await embedding.EmbedAsync(JsonConvert.SerializeObject(row));

                vectorModels.Add(new(row.Id, row.Title, row.Price, row.Description, embeddingResult.Embeddings.First()));
            }

            return vectorModels;
        }

        public static float CosineSimilarity(float[] datasourceVector, float[] queryVector)
        {
            if (datasourceVector.Length != queryVector.Length)
            {
                throw new ArgumentException("Datasource and query vectors must have the same length.");
            }

            return TensorPrimitives.CosineSimilarity(datasourceVector, queryVector);
        }
    }
}
