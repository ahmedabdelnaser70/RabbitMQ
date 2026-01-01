using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Producer.Services;
using Shared.Messages;

namespace Producer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SenderController : ControllerBase
    {
        private readonly IRbbitMQService _rbbitMQService;
        public SenderController(IRbbitMQService rbbitMQService)
        {
            _rbbitMQService = rbbitMQService;
        }

        [HttpPost("SendMessage")]
        public async Task<ActionResult> SendMessage([FromBody] FirstDemoMessage message)
        {
            try
            {
                _rbbitMQService.Publish(message);
                return Ok("Message sent to RabbitMQ successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
