using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EgitimPortali.API.DTOs;
using EgitimPortali.Core.Models;
using EgitimPortali.Core; 

namespace EgitimPortali.API.Services
{
    public class ContactMessageService : IContactMessageService
    {
        private readonly AppDbContext _context; 

        public ContactMessageService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ContactMessageDto?> GetByIdAsync(int id)
        {
            var message = await _context.ContactMessages
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (message == null) return null;

            return new ContactMessageDto
            {
                Id = message.Id,
                SenderName = message.SenderName,
                SenderEmail = message.SenderEmail,
                Subject = message.Subject,
                Message = message.Message,
                
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            };
        }

        public async Task<ContactMessageDto> CreateMessageAsync(CreateContactMessageDto newDto)
        {
            var contactMessage = new ContactMessage
            {
                SenderName = newDto.SenderName.Trim(),
                SenderEmail = newDto.SenderEmail.Trim().ToLower(),
                Subject = newDto.Subject.Trim(),
                Message = newDto.Message.Trim(),
               
            };

            await _context.ContactMessages.AddAsync(contactMessage);
            await _context.SaveChangesAsync();

            return new ContactMessageDto
            {
                Id = contactMessage.Id,
                SenderName = contactMessage.SenderName,
                SenderEmail = contactMessage.SenderEmail,
                Subject = contactMessage.Subject,
                Message = contactMessage.Message,
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            };
        }
    }
}