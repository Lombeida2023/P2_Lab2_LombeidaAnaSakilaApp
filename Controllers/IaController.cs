 using Microsoft.AspNetCore.Authorization;
  using Microsoft.AspNetCore.Mvc;
  using SakilaApp.Models.Ia;
  using SakilaApp.Services;

  namespace SakilaApp.Controllers;

  [Authorize]
  [Route("api/ia")]
  [ApiController]
  public class IaController : ControllerBase
  {
      private readonly OllamaService _ollama;

      public IaController(OllamaService ollama)
      {
          _ollama = ollama;
      }

      [HttpPost("generar")]
      public async Task<IActionResult> Generar([FromBody] OllamaRequest request)
      {
          if (string.IsNullOrWhiteSpace(request.Consulta))
              return BadRequest("La consulta no puede estar vacía.");

          var promptCompleto = $"Eres un asistente de una videoteca de películas. " +
                               $"Responde de forma breve y útil en español. " +
                               $"Pregunta del usuario: {request.Consulta}";

          var respuesta = await _ollama.GenerarRespuestaAsync(promptCompleto);
          return Ok(new OllamaResponse { Respuesta = respuesta });
      }
  }