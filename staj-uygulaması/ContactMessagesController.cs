using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace staj_uygulamasi
{
    [ApiController]//gelen veriyi otomatik doğrular.
    [Route("api/contact-messages")]//hangi url üzerinden erişileceğini belirler.
    public class ContactMessagesController:ControllerBase
    {
        [HttpPost]//bu method sadece post isteklerinde çalışır.
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult mesajgonder([FromBody] CreateContactMessageDto yeniMesajDto)//gelen json versini alır ve CreateContactMessageDto nesnesinin içne aktarır
        {
            return StatusCode(StatusCodes.Status201Created, new//doğrulamadan geçen işlem sonucuna 201 Created status kodu ile birlikte mesaj gönderir.
            {
                mesaj = "Mesajınız başarıyla gönderildi.",
                veri = yeniMesajDto
            });
        }
    }
}
