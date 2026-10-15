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
        public async Task<ActionResult<List<Event>>> GetTumEtkinlikler()
        {
            var etkinlikler = await _eventService.TumEtkinlikleriGetirAsync();
            return Ok(etkinlikler);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Event>> GetEtkinlikById(int id)
        {
            try
            {
                var etkinlik = await _eventService.IdIleGetirAsync(id);
                return Ok(etkinlik);
            }
            catch (System.Exception ex)
            {
                return NotFound(new { mesaj = ex.Message });
            }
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
                return BadRequest("URL'deki ID ile gönderilen verinin ID'si eşleşmiyor!");
            }
            return NoContent();
        }
    }
}