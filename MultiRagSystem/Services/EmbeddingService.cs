using Newtonsoft.Json;
using System.Net.Http.Headers;


namespace MultiRagSystem.Services
{
    public class EmbeddingService
    {
        private readonly string _apikey;
        public EmbeddingService(IConfiguration config)
        {
            _apikey = config["OpenAI:ApiKey"];
        }
        public async Task<List<float>> GetEmbedding(string text)
        {
            using (var client = new HttpClient())
            {
                var response = await client.GetAsync($"http://localhost:8000/embed?text={text}");
                var responseString = await response.Content.ReadAsStringAsync();
                dynamic result = JsonConvert.DeserializeObject(responseString);

                // JArray को List<float> में convert करो
                var embedding = ((Newtonsoft.Json.Linq.JArray)result.embedding).ToObject<List<float>>();
                return embedding;
            }
        }
        //public async Task<List<float>> GetEmbedding(string text)
        //{
        //    using (var client = new HttpClient())
        //    {
        //        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apikey);
        //        var requestData = new
        //        {
        //            input = text,
        //            model = "text-embedding-3-small"
        //        };
        //        var content = new StringContent(JsonConvert.SerializeObject(requestData),
        //            System.Text.Encoding.UTF8, "application/json");
        //        var response = await client.PostAsync(
        //            "https://api.openai.com/v1/embeddings", content);
        //        var responseString = await response.Content.ReadAsStringAsync();
        //        dynamic result = JsonConvert.DeserializeObject(responseString);
        //        var embedding = result.data[0].embedding;

        //        return ((IEnumerable<float>)embedding).ToList();
        //    }
        //}
    }
}
