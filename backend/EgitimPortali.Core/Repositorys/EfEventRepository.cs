using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EgitimPortali.Core.Models;

namespace EgitimPortali.Core.Repositories
{
    public class EfEventRepository : IEventRepository
    {
        private readonly AppDbContext _context;

        public EfEventRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Event>> TumEtkinlikleriGetirAsync()
        {
            return await _context.Events
                                 .Include(e => e.Category) 
                                 .ToListAsync();
        }

        public async Task<Event?> IdIleGetirAsync(int id)
        {
            return await _context.Events
                                 .Include(e => e.Category)
                                 .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task EtkinlikEkleAsync(Event @event)
        {
            await _context.Events.AddAsync(@event);

            await _context.SaveChangesAsync();
        }
    }
}