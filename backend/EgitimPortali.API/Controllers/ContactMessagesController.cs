using Microsoft.AspNetCore.Mvc;
using EgitimPortali.API.DTOs;
using EgitimPortali.Core.Models;
using EgitimPortali.Core;
using System;
using System.Threading.Tasks;

namespace EgitimPortali.API.Controllers
{
    [ApiController]
    [Route("api/contact")]
    public class ContactMessagesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ContactMessagesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] CreateContactMessageDto dto)
        {
            var yeniMesaj = new ContactMessage
            {
                SenderName = dto.SenderName,
                SenderEmail = dto.SenderEmail,
                Subject = dto.Subject,
                Message = dto.Message,
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            };

            await _context.ContactMessages.AddAsync(yeniMesaj);
            await _context.SaveChangesAsync();

            return StatusCode(201, new { message = "Mesajınız alındı ve veritabanına kaydedildi." });
        }
    }
}