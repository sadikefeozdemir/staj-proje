using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EgitimPortali.API.DTOs;
using EgitimPortali.Core.Models;
using EgitimPortali.Core;

namespace EgitimPortali.API.Services
{
    public class AnnouncementService : IAnnouncementService
    {
        private readonly AppDbContext _context;

        public AnnouncementService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<AnnouncementDto>> TumDuyurulariGetirAsync(string? search = null, string? category = null)
        {
            var query = _context.Announcements.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var lowerSearch = search.ToLower();
                query = query.Where(a =>
                    (a.Title != null && a.Title.ToLower().Contains(lowerSearch)) ||
                    (a.Content != null && a.Content.ToLower().Contains(lowerSearch)));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(a => a.Category == category);
            }

            return await query
                .OrderByDescending(a => a.Id)
                .Select(a => new AnnouncementDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    Content = a.Content,
                    CreatedAt = a.CreatedAt,
                    IsActive = a.IsActive,
                    CategoryName = a.Category ?? "Genel"
                })
                .ToListAsync();
        }

        public async Task<AnnouncementDto?> IdIleGetirAsync(int id)
        {
            var announcement = await _context.Announcements
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (announcement == null) return null;

            return new AnnouncementDto
            {
                Id = announcement.Id,
                Title = announcement.Title,
                Content = announcement.Content,
                CreatedAt = announcement.CreatedAt,
                IsActive = announcement.IsActive,
                CategoryName = announcement.Category ?? "Genel"
            };
        }

        public async Task<AnnouncementDto> DuyuruEkleAsync(CreateAnnouncementDto createDto)
        {
            var announcement = new Announcement
            {
                Title = createDto.Title,
                Content = createDto.Content,
                CreatedAt = DateTime.UtcNow,
                IsActive = createDto.IsActive,
                Category = "Genel"
            };

            await _context.Announcements.AddAsync(announcement);
            await _context.SaveChangesAsync();

            return new AnnouncementDto
            {
                Id = announcement.Id,
                Title = announcement.Title,
                Content = announcement.Content,
                CreatedAt = announcement.CreatedAt,
                IsActive = announcement.IsActive,
                CategoryName = announcement.Category
            };
        }
    }
}