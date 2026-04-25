using Microsoft.AspNetCore.Mvc;
using ROAM.Models;
using ROAM.Services;

namespace ROAM.Controllers
{
    
        [ApiController]
        [Route("api/[controller]")]
        public class TravelController : ControllerBase
        {
            private readonly OllamaService _ollamaService;

            public TravelController(OllamaService ollamaService)
            {
                _ollamaService = ollamaService;
            }

            [HttpPost("chat")]
            public async Task<IActionResult> Chat([FromBody] ChatRequest request)
            {
                if (string.IsNullOrEmpty(request.Message))
                    return BadRequest("Message cannot be empty");

                var reply = await _ollamaService.AskAsync(request.Message);

                return Ok(new ChatResponse { Reply = reply });
            }

            [HttpPost("persona")]
            public IActionResult SetPersona([FromBody] PersonaRequest request)
            {
                if (request == null)
                    return BadRequest("Persona cannot be empty");

                _ollamaService.SetPersona(
                request.TravelStyle,
                request.Loves,
                request.Hates
                );

                return Ok(new { message = "Got it! I'll personalise all suggestions for you." });
            }

    }
    
}
