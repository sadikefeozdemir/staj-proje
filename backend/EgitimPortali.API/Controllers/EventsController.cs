using EgitimPortali.API.DTOs;
using EgitimPortali.API.Services;
using EgitimPortali.Core;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Net;
using System.Threading.Tasks;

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
        public async Task<ActionResult<PagedResponse<EventListDto>>> GetTumEtkinlikler(
        [FromQuery] string? search,
        [FromQuery] int? categoryId,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        [FromQuery] string? sortBy = "date",
        [FromQuery] string? sortOrder = "asc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
        {
            var etkinlikler = await _eventService.TumEtkinlikleriGetirAsync(search, categoryId, fromDate, toDate, sortBy, sortOrder, page, pageSize);
            return Ok(etkinlikler);
        }

        [HttpGet("{slug}")]
        public async Task<ActionResult<EventDetailDto>> GetEtkinlikBySlug(string slug)
        {
            var decodedSlug = WebUtility.UrlDecode(slug).Trim().ToLower();
            var etkinlikDto = await _eventService.SlugIleGetirAsync(decodedSlug);

            if (etkinlikDto == null)
            {
                return NotFound(new ProblemDetails
                {
                    Status = 404,
                    Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.4",
                    Title = "Etkinlik Bulunamadı",
                    Detail = $"Sistemde '{decodedSlug}' adresine (slug) sahip bir etkinlik bulunmamaktadır."
                });
            }

            return Ok(etkinlikDto);
        }

        [HttpPost]
        public async Task<ActionResult> EtkinlikOlustur([FromBody] EventCreateDto yeniEtkinlikDto)
        {
            var olusturulanEtkinlikDto = await _eventService.EtkinlikEkleAsync(yeniEtkinlikDto);
            return CreatedAtAction(nameof(GetEtkinlikBySlug), new { slug = olusturulanEtkinlikDto.Slug }, olusturulanEtkinlikDto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> EtkinlikGuncelle(int id, [FromBody] EventUpdateDto guncelVeriDto)
        {
            if (id != guncelVeriDto.Id)
            {
                return BadRequest(new ProblemDetails
                {
                    Status = 400,
                    Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.1",
                    Title = "Geçersiz İstek (ID Uyuşmazlığı)",
                    Detail = $"URL üzerinden gönderilen ID ({id}) ile gövdedeki etkinlik ID ({guncelVeriDto.Id}) eşleşmiyor."
                });
            }

            var result = await _eventService.EtkinlikGuncelleAsync(id, guncelVeriDto);

            if (!result)
            {
                return NotFound(new ProblemDetails { Status = 404, Title = "Güncellenecek Etkinlik Bulunamadı" });
            }

            return NoContent();
        }
    }
}