using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace QuickSheetOllama;

/// <summary>
/// QuickSheet extension: local AI via Ollama (http://localhost:11434).
/// Prefix: ollama:
/// Usage:
///   ollama: what is the capital of France
///   ollama: model mistral explain recursion
///   ollama: models
///   ollama: summarize <text>
/// </summary>
class Program
{
    static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(60) };
    const string DefaultModel = "llama3";
    const string OllamaBase = "http://localhost:11434";

    static async Task Main()
    {
        string? line;
        while ((line = Console.ReadLine()) != null)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            Request? req;
            try { req = JsonSerializer.Deserialize<Request>(line); }
            catch { continue; }

            if (req == null || string.IsNullOrWhiteSpace(req.Input)) continue;

            var response = await HandleRequest(req.Input.Trim());
            var resp = new Response { Output = response };
            Console.WriteLine(JsonSerializer.Serialize(resp));
        }
    }

    static async Task<string> HandleRequest(string input)
    {
        try
        {
            // "models" — list installed models
            if (input.Equals("models", StringComparison.OrdinalIgnoreCase))
                return await ListModels();

            // "model <name> <prompt>" — use specific model
            string model = DefaultModel;
            string prompt = input;

            if (input.StartsWith("model ", StringComparison.OrdinalIgnoreCase))
            {
                var parts = input.Substring(6).TrimStart();
                var spaceIdx = parts.IndexOf(' ');
                if (spaceIdx > 0)
                {
                    model = parts.Substring(0, spaceIdx).Trim();
                    prompt = parts.Substring(spaceIdx + 1).Trim();
                }
                else
                {
                    return $"Usage: ollama: model {parts} <your prompt>";
                }
            }

            return await Generate(model, prompt);
        }
        catch (HttpRequestException)
        {
            return "⚠ Ollama not running — start with: ollama serve";
        }
        catch (TaskCanceledException)
        {
            return "⚠ Timeout — model may be loading. Try again.";
        }
        catch (Exception ex)
        {
            return $"⚠ Error: {ex.Message}";
        }
    }

    static async Task<string> ListModels()
    {
        var resp = await Http.GetAsync($"{OllamaBase}/api/tags");
        resp.EnsureSuccessStatusCode();
        var json = await resp.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(json);

        var models = new List<string>();
        if (doc.RootElement.TryGetProperty("models", out var arr))
        {
            foreach (var m in arr.EnumerateArray())
            {
                var name = m.GetProperty("name").GetString() ?? "?";
                var size = m.TryGetProperty("size", out var s) ? s.GetInt64() : 0;
                var sizeStr = size > 0 ? $" ({size / (1024 * 1024 * 1024.0):F1}GB)" : "";
                models.Add($"{name}{sizeStr}");
            }
        }

        return models.Count > 0
            ? $"Models: {string.Join(", ", models)}"
            : "No models installed — run: ollama pull llama3";
    }

    static async Task<string> Generate(string model, string prompt)
    {
        var payload = new
        {
            model,
            prompt,
            stream = false,
            options = new { num_predict = 200 }
        };

        var content = new StringContent(
            JsonSerializer.Serialize(payload),
            Encoding.UTF8,
            "application/json");

        var resp = await Http.PostAsync($"{OllamaBase}/api/generate", content);

        if (!resp.IsSuccessStatusCode)
        {
            var err = await resp.Content.ReadAsStringAsync();
            if (err.Contains("not found"))
                return $"⚠ Model '{model}' not found. Run: ollama pull {model}";
            return $"⚠ Ollama error ({resp.StatusCode})";
        }

        var json = await resp.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(json);

        var response = doc.RootElement.TryGetProperty("response", out var r)
            ? r.GetString() ?? ""
            : "";

        // Collapse to single line for cell display
        response = response.Replace("\r\n", " ").Replace("\n", " ").Trim();

        // Truncate long responses for cell readability
        if (response.Length > 500)
            response = response.Substring(0, 497) + "...";

        return response.Length > 0 ? response : "(empty response)";
    }
}

class Request
{
    [JsonPropertyName("input")]
    public string Input { get; set; } = "";
}

class Response
{
    [JsonPropertyName("output")]
    public string Output { get; set; } = "";
}
