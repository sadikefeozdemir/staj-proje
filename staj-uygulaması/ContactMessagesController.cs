using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace staj_uygulamasi
{
    [ApiController]
    [Route("api/contact-messages")]
    public class ContactMessagesController:ControllerBase
    {
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult mesajgonder([FromBody] CreateContactMessageDto yeniMesajDto)
        {
            return StatusCode(StatusCodes.Status201Created, new
            {
                mesaj = "Mesajınız başarıyla gönderildi.",
                veri = yeniMesajDto
            });
        }
    }
}
