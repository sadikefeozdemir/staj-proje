using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using EgitimPortali.API.DTOs;
using EgitimPortali.API.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EgitimPortali.API.Controllers
{
    [ApiController]
    [Route("api/announcements")]
    public class AnnouncementsController : ControllerBase
    {
        private readonly IAnnouncementService _announcementService;

        public AnnouncementsController(IAnnouncementService announcementService)
        {
            _announcementService = announcementService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<AnnouncementDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] string? category)
        {
            var duyurular = await _announcementService.TumDuyurulariGetirAsync(search, category);
            return Ok(duyurular);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateAnnouncementDto dto)
        {
            try
            {
                await _announcementService.DuyuruEkleAsync(dto);
                return StatusCode(201, new { message = "Duyuru veritabanına başarıyla eklendi." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}   