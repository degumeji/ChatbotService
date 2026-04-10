using Microsoft.AspNetCore.Mvc;
using ChatbotService.Models;
using ChatbotService.Services;

namespace ChatbotService.Controllers
{
    [ApiController]
    [Route("messages")]
    public class MessagesController : ControllerBase
    {
        private readonly ChatbotEngine _engine;
        public MessagesController(ChatbotEngine engine) => _engine = engine;

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] UserMessageRequest request, CancellationToken cancellationToken)
        {
            if (request == null || string.IsNullOrEmpty(request.Text)) return BadRequest();
            
            try
            {
                var response = await _engine.ProcessMessage(request.ConversationId, request.Text);
                return Ok(new { response });
            }
            catch (Exception)
            {
                return StatusCode(500, new { response = "Ups, ocurrió un error interno. Por favor intenta de nuevo en unos minutos." });
            }
        }
    }
}