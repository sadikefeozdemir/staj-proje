using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EgitimPortali.API.DTOs;
using Microsoft.Extensions.Logging;

namespace EgitimPortali.API.Controllers
{
    [ApiController]
    [Route("api/contact-messages")]
    public class ContactMessagesController : ControllerBase
    {
        private readonly ILogger<ContactMessagesController> _logger;

        public ContactMessagesController(ILogger<ContactMessagesController> logger)
        {
            _logger = logger;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public IActionResult MesajGonder([FromBody] CreateContactMessageDto yeniMesajDto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("İletişim mesajı eklenirken doğrulama (validation) hatası alındı.");
                return ValidationProblem(ModelState);
            }

            _logger.LogInformation("Sisteme yeni bir iletişim mesajı eklendi.");
            return StatusCode(StatusCodes.Status201Created, yeniMesajDto);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public IActionResult MesajGetir(int id)
        {
            var message = default(object);

            if (message == null)
            {
                _logger.LogWarning("Aranan iletişim mesajı bulunamadı. Aranan ID: {Id}", id);
                return NotFound(new ProblemDetails
                {
                    Title = "Kayıt Bulunamadı",
                    Detail = $"Sistemde {id} kimlik numarasına sahip bir iletişim mesajı bulunmamaktadır.",
                    Status = StatusCodes.Status404NotFound,
                    Type = "https://tools.ietf.org/html/rfc7231#section-6.5.4"
                });
            }

            return Ok(message);
        }
    }
}