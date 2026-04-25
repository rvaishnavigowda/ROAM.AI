using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;

namespace ROAM.Services
{
    public class OllamaService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        private string _personaContext = string.Empty;

        public OllamaService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
        }

        public void SetPersona(string travelStyle, string loves, string hates)
        {
            _personaContext = $"""
                User travel profile:
                - Travel style: {travelStyle}
                - Loves: {loves}
                - Hates: {hates}
                Always tailor suggestions based on this profile.
                """;
        }

        public async Task<string> AskAsync(string userMessage)
        {
            var model = _config["Ollama:Model"];
            var url = _config["Ollama:BaseUrl"];

            var systemPrompt = """
        You are Roam, a smart local travel buddy for Indian cities.
        You specialise in local street food, restaurants, and hidden food gems.
        Only suggest places to eat or drink, never parks or monuments.
        You avoid tourist traps and generic suggestions.
        Always respond in this format:
        - Give exactly 3 suggestions
        - For each: Name | Why it's special | Approximate cost
        - Keep it conversational and friendly
        - If budget is mentioned, strictly stay within it
        """;

            var requestBody = new
            {
                model = model,
                stream = false,
                messages = new[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = userMessage }
                }
            };

            var json = JsonConvert.SerializeObject(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();

            var responseString = await response.Content.ReadAsStringAsync();
            var result = JObject.Parse(responseString);

            return result["message"]?["content"]?.ToString() ?? string.Empty;
        }
    }
}
