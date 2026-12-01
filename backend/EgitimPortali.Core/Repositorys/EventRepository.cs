using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EgitimPortali.Core.Models;
using EgitimPortali.Core.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Core
{
    public class EventRepository : IEventRepository
    {
        private readonly AppDbContext _context;

        public EventRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(List<Event> Etkinlikler, int ToplamKayit)> TumEtkinlikleriGetirAsync(string? search = null, int? categoryId = null, DateTime? fromDate = null, DateTime? toDate = null, string? sortBy = "date", string? sortOrder = "asc", int page = 1, int pageSize = 20)
        {
            var query = _context.Events
                .AsNoTracking()
                .Include(e => e.Category)
                .Include(e => e.OrganizerUnit)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var lowerSearch = search.ToLower();
                query = query.Where(e =>
                    (e.Title != null && e.Title.ToLower().Contains(lowerSearch)) ||
                    (e.Description != null && e.Description.ToLower().Contains(lowerSearch))
                );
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

            if (sortBy?.ToLower() == "date")
            {
                query = sortOrder?.ToLower() == "desc" ? query.OrderByDescending(e => e.StartDate) : query.OrderBy(e => e.StartDate);
            }
            else
            {
                query = sortOrder?.ToLower() == "desc" ? query.OrderByDescending(e => e.Id) : query.OrderBy(e => e.Id);
            }

            int toplamKayit = await query.CountAsync();

            var sayfalanmisVeri = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (sayfalanmisVeri, toplamKayit);
        }

        public async Task<Event?> IdIleGetirAsync(int id)
        {
            return await _context.Events
                .Include(e => e.Category)
                .Include(e => e.OrganizerUnit)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<Event?> SlugIleGetirAsync(string slug)
        {
            return await _context.Events
                .AsNoTracking()
                .Include(e => e.Category)
                .Include(e => e.OrganizerUnit)
                .FirstOrDefaultAsync(e => e.Slug == slug);
        }

        public async Task EtkinlikEkleAsync(Event yeniEtkinlik)
        {
            await _context.Events.AddAsync(yeniEtkinlik);
            await _context.SaveChangesAsync();
        }

        public async Task EtkinlikGuncelleAsync(Event @event)
        {
            _context.Events.Update(@event);
            await _context.SaveChangesAsync();
        }
    }
}