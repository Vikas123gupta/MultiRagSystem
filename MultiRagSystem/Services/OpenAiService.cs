using Newtonsoft.Json;
using OllamaSharp;
using System.Net.Http.Headers;
using System.Text;

namespace MultiRagSystem.Services
{
    public class OpenAiService
    {
        private readonly OllamaApiClient _client;

        public OpenAiService()
        {
            _client = new OllamaApiClient("http://localhost:11434");
            _client.SelectedModel = "llama3";
        }

        public async Task<string> GetAnswer(string question, string context)
        {
            string prompt = $@"Answer the question using ONLY the given context.Context:{context}Question:{question}";

            StringBuilder fullResponse = new StringBuilder();
            try
            {
                await foreach (var stream in _client.GenerateAsync(prompt))
                {
                    fullResponse.Append(stream.Response);
                }
            }
            catch
            {

            }
            return fullResponse.ToString();
        }
        //private readonly string _apiKey;

        //public OpenAiService(IConfiguration config)
        //{
        //    _apiKey = config["CloudeAI:ApiKey"];
        //}
        //public async Task<string> GetAnswer(string question, string context)
        //{
        //    using (var client = new HttpClient())
        //    {
        //        client.DefaultRequestHeaders.Add("x-api-key", _apiKey);
        //        client.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");

        //        var requestData = new
        //        {
        //            model = "claude-3-haiku-20240307",
        //            max_tokens = 500,
        //            messages = new[]
        //            {
        //        new {
        //            role = "user",
        //            content = new[]
        //            {
        //                new {
        //                    type = "text",
        //                    text = $"Context:\n{context}\n\nQuestion:\n{question}"
        //                }
        //            }
        //        }
        //    }
        //        };
        //        Console.WriteLine(requestData);
        //        var content = new StringContent(
        //            JsonConvert.SerializeObject(requestData),
        //            Encoding.UTF8,
        //            "application/json");

        //        var response = await client.PostAsync(
        //            "https://api.anthropic.com/v1/messages",
        //            content);

        //        var responseString = await response.Content.ReadAsStringAsync();

        //        Console.WriteLine(responseString); 

        //        dynamic result = JsonConvert.DeserializeObject(responseString);

        //        return result.content[0].text.ToString();
        //    }
        //}

        //public async Task<string> GetAnswer(string question, string context)
        //{
        //    using (var client = new HttpClient())
        //    {
        //        client.DefaultRequestHeaders.Authorization =
        //            new AuthenticationHeaderValue("Bearer", _apiKey);

        //        var requestData = new
        //        {
        //            model = "gpt-4o-mini",
        //            messages = new[]
        //            {
        //                new { role = "system", content = "Answer only from given context" },
        //                new { role = "user", content = $"Context:\n{context}\n\nQuestion:\n{question}" }
        //            }
        //        };

        //        var content = new StringContent(
        //            JsonConvert.SerializeObject(requestData),
        //            System.Text.Encoding.UTF8,
        //            "application/json");

        //        var response = await client.PostAsync(
        //            "https://api.openai.com/v1/chat/completions",
        //            content);

        //        var responseString = await response.Content.ReadAsStringAsync();

        //        dynamic result = JsonConvert.DeserializeObject(responseString);

        //        return result.choices[0].message.content.ToString();
        //    }
        //}
    }
}
