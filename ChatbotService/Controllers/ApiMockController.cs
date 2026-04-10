using Microsoft.AspNetCore.Mvc;
using ChatbotService.Models;

namespace ChatbotService.Controllers
{
    [ApiController]
    [Route("api-mock")]
    public class ApiMockController : ControllerBase
    {
        private static Dictionary<string, object> _tickets = new();

        // 🔐 Simula obtención de token
        [HttpPost("oauth/token")]
        public IActionResult GetToken([FromBody] dynamic body)
        {
            return Ok(new
            {
                access_token = "mock-token-123",
                token_type = "Bearer",
                expires_in = 3600
            });
        }

        // 🎫 Crear ticket
        [HttpPost("tickets")]
        public IActionResult CreateTicket([FromBody] TicketData data)
        {
            var id = Guid.NewGuid().ToString();

            var ticket = new
            {
                id,
                status = "OPEN",
                createdAt = DateTime.UtcNow,
                data
            };

            _tickets[id] = ticket;

            return Ok(new
            {
                id
            });
        }

        // 🔍 Consultar estado de ticket
        [HttpGet("tickets/{id}")]
        public IActionResult GetTicket(string id)
        {
            if (_tickets.ContainsKey(id))
            {
                return Ok(_tickets[id]);
            }

            return NotFound(new
            {
                message = "Ticket no encontrado"
            });
        }
    }
}