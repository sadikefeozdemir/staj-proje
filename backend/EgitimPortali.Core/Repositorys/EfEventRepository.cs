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

        public async Task<List<Event>> TumEtkinlikleriGetirAsync(string? search = null, int? categoryId = null, int page = 1, int pageSize = 20)
        {
            // 1. Temel sorguyu oluştur (Henüz veritabanına gitmez)
            var query = _context.Events
                                .AsNoTracking()
                                .Include(e => e.Category)
                                .Where(e => !e.IsDeleted)
                                .AsQueryable();

            // 2. Arama filtresi varsa ekle
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e => e.Title.Contains(search) || e.Description.Contains(search));
            }

            // 3. Kategori filtresi varsa ekle
            if (categoryId.HasValue)
            {
                query = query.Where(e => e.CategoryId == categoryId.Value);
            }

            // 4. Sıralama ve Sayfalama (Pagination) işlemini uygulayıp veritabanına sorguyu gönder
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
                                 .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);
        }

        public async Task EtkinlikEkleAsync(Event @event)
        {
            await _context.Events.AddAsync(@event);
            await _context.SaveChangesAsync();
        }
    }
}