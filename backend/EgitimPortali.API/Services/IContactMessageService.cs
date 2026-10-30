using EgitimPortali.API.DTOs;

namespace EgitimPortali.API.Services
{
    public interface IContactMessageService
    {
      
        ContactMessageDto? GetMessageById(int id);

        ContactMessageDto CreateMessage(CreateContactMessageDto newDto);
    }
}