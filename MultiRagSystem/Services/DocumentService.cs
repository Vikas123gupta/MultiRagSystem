using Dapper;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;

namespace MultiRagSystem.Services
{
    public class DocumentService
    {
        private readonly string _connectionstring;
        public DocumentService(IConfiguration config)
        {
            _connectionstring = config.GetConnectionString("DefaultConnection");
        }
        public async Task SaveChunkAsync(string content, List<float> embedding)
        {
            using (var connection = new SqlConnection(_connectionstring))
            {
                var query = @"INSERT INTO Documents (Content, Embedding) 
                              VALUES (@Content, @Embedding)";
                await connection.ExecuteAsync(query, new
                {
                    Content = content,
                    Embedding = JsonConvert.SerializeObject(embedding)
                });
            }
        }
        public double CosineSimilarity(List<float> v1, List<float> v2)
        {
            double dot = 0.0;
            double mag1 = 0.0;
            double mag2 = 0.0;

            for (int i = 0; i < v1.Count; i++)
            {
                dot += v1[i] * v2[i];
                mag1 += Math.Pow(v1[i], 2);
                mag2 += Math.Pow(v2[i], 2);
            }

            return dot / (Math.Sqrt(mag1) * Math.Sqrt(mag2));
        }
        public async Task<List<(string Content, List<float> Embedding)>> GetAllDocuments()
        {
            using (var connection = new SqlConnection(_connectionstring))
            {
                var query = "SELECT Content, Embedding FROM Documents";

                var data = await connection.QueryAsync(query);

                var result = new List<(string, List<float>)>();

                foreach (var item in data)
                {
                    var embedding = JsonConvert.DeserializeObject<List<float>>(item.Embedding.ToString());
                    result.Add((item.Content.ToString(), embedding));
                }

                return result;
            }
        }
        public async Task<List<string>> GetTopMatches(List<float> questionEmbedding)
        {
            var docs = await GetAllDocuments();

            var scored = docs.Select(d => new
            {
                Content = d.Content,
                Score = CosineSimilarity(questionEmbedding, d.Embedding)
            });

            var topMatches = scored
                .OrderByDescending(x => x.Score)
                .Take(3)
                .Select(x => x.Content)
                .ToList();

            return topMatches;
        }
    }
}
