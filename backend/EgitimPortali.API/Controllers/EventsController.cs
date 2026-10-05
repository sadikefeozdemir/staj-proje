using Microsoft.AspNetCore.Mvc;
using EgitimPortali.Core;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace EgitimPortali.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventsController : ControllerBase
    {
        private readonly IEventRepository _repository;

        public EventsController(IEventRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<List<Etkinlik>>> GetTumEtkinlikler()
        {
            var etkinlikler = await _repository.TumEtkinlikleriGetirAsync();
            return Ok(etkinlikler); 
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Etkinlik>> GetEtkinlikById(int id)
        {
            try
            {
                var etkinlik = await _repository.IdIleGetirAsync(id);
                return Ok(etkinlik); 
            }
            catch (System.Exception ex)
            {
                return NotFound(new { mesaj = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult> EtkinlikOlustur([FromBody] Etkinlik yeniEtkinlik)
        {
            await _repository.EtkinlikEkleAsync(yeniEtkinlik);

            return CreatedAtAction(nameof(GetEtkinlikById), new { id = yeniEtkinlik.Id }, yeniEtkinlik);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> EtkinlikGuncelle(int id, [FromBody] Etkinlik guncelVeri)
        {

            if (id != guncelVeri.Id)
            {
                return BadRequest("URL'deki ID ile gönderilen verinin ID'si eşleşmiyor!"); 
            }


            return NoContent(); 
        }
    }
}