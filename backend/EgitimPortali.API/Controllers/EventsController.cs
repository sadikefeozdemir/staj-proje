using Microsoft.AspNetCore.Mvc;
using EgitimPortali.Core;
using EgitimPortali.Core.Models;
using EgitimPortali.API.Services;
using EgitimPortali.API.DTOs;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace EgitimPortali.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _eventService;

        public EventsController(IEventService eventService)
        {
            _eventService = eventService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Event>>> GetTumEtkinlikler(
            [FromQuery] string? search,
            [FromQuery] int? categoryId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            // URL'den gelen query parametreleri servise iletiliyor
            var etkinlikler = await _eventService.TumEtkinlikleriGetirAsync(search, categoryId, page, pageSize);
            return Ok(etkinlikler);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Event>> GetEtkinlikById(int id)
        {
            var etkinlik = await _eventService.IdIleGetirAsync(id);

            if (etkinlik == null)
            {
                return NotFound(new ProblemDetails
                {
                    Status = 404,
                    Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.4",
                    Title = "Kayıt Bulunamadı",
                    Detail = $"Sistemde '{id}' numaralı bir etkinlik bulunmamaktadır."
                });
            }

            return Ok(etkinlik);
        }

        [HttpPost]
        public async Task<ActionResult> EtkinlikOlustur([FromBody] EventCreateDto yeniEtkinlikDto)
        {
            var gercekEtkinlik = new Event
            {
                Title = yeniEtkinlikDto.Title,
                Slug = yeniEtkinlikDto.Slug,
                Description = yeniEtkinlikDto.Description,
                StartDate = yeniEtkinlikDto.StartDate,
                LocationType = yeniEtkinlikDto.LocationType,
                CategoryId = yeniEtkinlikDto.CategoryId
            };

            await _eventService.EtkinlikEkleAsync(gercekEtkinlik);

            return CreatedAtAction(nameof(GetEtkinlikById), new { id = gercekEtkinlik.Id }, gercekEtkinlik);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> EtkinlikGuncelle(int id, [FromBody] Event guncelVeri)
        {
            if (id != guncelVeri.Id)
            {
                return BadRequest(new ProblemDetails
                {
                    Status = 400,
                    Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.1",
                    Title = "Geçersiz İstek (ID Uyuşmazlığı)",
                    Detail = $"URL üzerinden gönderilen ID ({id}) ile gövdedeki etkinlik ID ({guncelVeri.Id}) eşleşmiyor."
                });
            }

            return NoContent();
        }
    }
}