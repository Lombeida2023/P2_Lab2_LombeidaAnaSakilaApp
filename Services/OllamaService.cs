using System.Text;
  using System.Text.Json;

  namespace SakilaApp.Services;

  public class OllamaService
  {
      private readonly HttpClient _http;
      private const string ModeloUsado = "qwen2.5:0.5b";
      private const string UrlBase = "http://localhost:11434/api/generate";

      public OllamaService(HttpClient http)
      {
          _http = http;
      }

      public async Task<string> GenerarRespuestaAsync(string prompt)
      {
          var cuerpo = new
          {
              model = ModeloUsado,
              prompt = prompt,
              stream = false
          };

          var json = JsonSerializer.Serialize(cuerpo);
          var contenido = new StringContent(json, Encoding.UTF8, "application/json");

          var respuesta = await _http.PostAsync(UrlBase, contenido);
          respuesta.EnsureSuccessStatusCode();

          var texto = await respuesta.Content.ReadAsStringAsync();
          using var doc = JsonDocument.Parse(texto);
          return doc.RootElement.GetProperty("response").GetString() ?? string.Empty;
      }
  }
