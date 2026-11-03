using System;
using System.Collections.Generic;
using System.Linq;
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

        public async Task<List<Event>> TumEtkinlikleriGetirAsync(string? search = null, int? categoryId = null, DateTime? fromDate = null, DateTime? toDate = null, int page = 1, int pageSize = 20)
        {
            var query = _context.Events
                                .AsNoTracking()
                                .Include(e => e.Category)
                                .Where(e => !e.IsDeleted) 
                                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e => e.Title.Contains(search) || e.Description.Contains(search));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(e => e.CategoryId == categoryId.Value);
            }

            if (fromDate.HasValue)
            {
                query = query.Where(e => e.StartDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(e => e.StartDate <= toDate.Value);
            }

            return await query.OrderBy(e => e.StartDate)
                              .Skip((page - 1) * pageSize)
                              .Take(pageSize)
                              .ToListAsync();
        }

        public async Task<Event?> IdIleGetirAsync(int id)
        {
            return await _context.Events
                                 .AsNoTracking()
                                 .Include(e => e.Category)
                                 .FirstOrDefaultAsync(e => id == e.Id && !e.IsDeleted);
        }

        public async Task<Event?> SlugIleGetirAsync(string slug)
        {
            return await _context.Events
                                 .AsNoTracking()
                                 .Include(e => e.Category)
                                 .FirstOrDefaultAsync(e => e.Slug == slug && !e.IsDeleted);
        }

        public async Task EtkinlikEkleAsync(Event @event)
        {
            await _context.Events.AddAsync(@event);
            await _context.SaveChangesAsync();
        }
    }
}