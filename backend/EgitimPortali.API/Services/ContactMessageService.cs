using EgitimPortali.API.DTOs;
using EgitimPortali.Core;
using EgitimPortali.Core.Models;
using System.Threading.Tasks;


namespace EgitimPortali.API.Services
{
    public class ContactMessageService : IContactMessageService
    {
        private readonly AppDbContext _context;

        public ContactMessageService(AppDbContext context)
        {
            _context = context;
        }

       
        public async Task MesajGonderAsync(CreateContactMessageDto createContactMessageDto)
        {

            await Task.CompletedTask;
        }
    }
}