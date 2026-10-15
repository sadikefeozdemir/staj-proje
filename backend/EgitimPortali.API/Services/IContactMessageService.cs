using System.Threading.Tasks;
using EgitimPortali.API.DTOs;

namespace EgitimPortali.API.Services
{
    public interface IContactMessageService
    {
        Task MesajGonderAsync(CreateContactMessageDto dto);
    }
}