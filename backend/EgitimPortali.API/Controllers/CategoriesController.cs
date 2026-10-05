using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace EgitimPortali.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<object>> GetTumKategoriler()
        {
            var sahteKategoriler = new List<object>
            {
                new { Id = 1, Name = "Yazılım Geliştirme", IsActive = true },
                new { Id = 2, Name = "Sistem ve Ağ", IsActive = true }
            };

            return Ok(sahteKategoriler);
        }
    }
}