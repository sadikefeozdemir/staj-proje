using Microsoft.AspNetCore.Mvc;
using System;

namespace staj_uygulamasi.Controllers
{
    [ApiController]//http isteklerini karşılayan bir web apı controller olduğunu belirtir.
    [Route("api/health")]//Taraıcıdan api/health adresine gelen istekleri bu sınıfa gelmesini sağlar.
    public class HealthController : ControllerBase//yanıt metotlarını kullanmamzı sağlar.
    {
       
        [HttpGet]//tarayıcıdan gelen GET isteklerini karşılar.
        public IActionResult GetHealth()
        {
            return Ok(new
            {
                Status = "Healthy",
                Project = "Eğitim ve Etkinlik Duyuru Portalı API",
                Timestamp = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss")
            });
        }

      
        [HttpGet("hello")]//adresin sonuna hello eklenince bu methodun çalışmasını sağlar.
        public IActionResult GetHello()
        {
            return Ok(new
            {
                Message = "Merhaba! İlk Web API endpoint'i çalışıyor."
            });
        }
    }
}