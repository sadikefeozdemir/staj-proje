using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EgitimPortali.API.DTOs;
using EgitimPortali.API.Services;

namespace staj_uygulamasi
{
    [ApiController]
    [Route("api/contact-messages")]
    public class ContactMessagesController : ControllerBase
    {
       

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult MesajGonder([FromBody] CreateContactMessageDto yeniMesajDto)
        {
            
            return StatusCode(StatusCodes.Status201Created, new
            {
                mesaj = "Mesajınız başarıyla alındı (Statik Mock Yanıt).",
                veri = yeniMesajDto
            });
        }
    }
}