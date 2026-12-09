using Microsoft.AspNetCore.Mvc;
using EgitimPortali.API.DTOs;
using EgitimPortali.API.Services;
using System.Threading.Tasks;

namespace EgitimPortali.API.Controllers
{
    [ApiController]
    [Route("api/events")]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _eventService;

        public EventsController(IEventService eventService)
        {
            _eventService = eventService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? search = null,
            [FromQuery] int? categoryId = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null,
            [FromQuery] string? sortBy = "date",
            [FromQuery] string? sortOrder = "asc",
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var pagedResult = await _eventService.TumEtkinlikleriGetirAsync(search, categoryId, fromDate, toDate, sortBy, sortOrder, page, pageSize);
            return Ok(pagedResult);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var etkinlik = await _eventService.IdIleGetirAsync(id);
            if (etkinlik == null)
            {
                return NotFound(new { message = "Etkinlik bulunamadı." });
            }
            return Ok(etkinlik);
        }

        [HttpGet("{slug}")]
        public async Task<IActionResult> GetBySlug(string slug)
        {
            var etkinlik = await _eventService.SlugIleGetirAsync(slug);

            if (etkinlik == null)
            {
                return NotFound(new { message = "Etkinlik bulunamadı." });
            }
            return Ok(etkinlik);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EventCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var yeniEtkinlikDto = await _eventService.EtkinlikEkleAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = yeniEtkinlikDto.Id }, yeniEtkinlikDto);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] EventUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var basariliMi = await _eventService.EtkinlikGuncelleAsync(id, dto);
            if (!basariliMi)
            {
                return NotFound(new { message = "Güncellenecek etkinlik bulunamadı." });
            }

            return NoContent();
        }
    }
}
