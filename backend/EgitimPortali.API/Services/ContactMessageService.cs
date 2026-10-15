using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EgitimPortali.API.DTOs;

namespace EgitimPortali.API.Services
{
    public class ContactMessageService : IContactMessageService
    {
        private static readonly List<ContactMessageDto> _messages = new();
        private static int _nextId = 1;

        public List<ContactMessageDto> GetAll()
        {
            return _messages;
        }

        public void Add(CreateContactMessageDto createDto)
        {
            var message = new ContactMessageDto
            {
                Id = _nextId++,
                FullName = createDto.FullName,
                Email = createDto.Email,
                Subject = createDto.Subject,
                Message = createDto.Message,
                CreatedAt = DateTime.Now
            };

            _messages.Add(message);
        }

        // Interface (IContactMessageService) Metodu
        public async Task MesajGonderAsync(CreateContactMessageDto createDto)
        {
            Add(createDto);
            await Task.CompletedTask;
        }
    }
}