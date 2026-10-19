using System;
using EgitimPortali.API.DTOs;

namespace EgitimPortali.API.Services
{
    public class ContactMessageService : IContactMessageService
    {
        public ContactMessageDto? GetMessageById(int id)
        {
           
            return null;
        }

        public ContactMessageDto CreateMessage(CreateContactMessageDto newDto)
        {
           
            return new ContactMessageDto
            {
                Id = 1,
                SenderName = newDto.SenderName,
                SenderEmail = newDto.SenderEmail,
                Subject = newDto.Subject,
                Message = newDto.Message,
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            };
        }
    }
}