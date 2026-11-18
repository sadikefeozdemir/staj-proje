
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EgitimPortali.API.DTOs;
using EgitimPortali.Core;
using EgitimPortali.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.API.Services
{
    public class AnnouncementService : IAnnouncementService
    {
        private readonly AppDbContext _context;

        public AnnouncementService(AppDbContext context)
        {
            _context = context;
        }

        // Tüm duyuruları getir ve kategoriye göre filtrele
        public async Task<List<AnnouncementDto>> TumDuyurulariGetirAsync(
            string? search = null,
            string? category = null)
        {
            var query = _context.Announcements
                .AsNoTracking()
                .Where(a => !a.IsDeleted);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var arama = search.Trim().ToLower();

                query = query.Where(a =>
                    a.Title.ToLower().Contains(arama) ||
                    a.Content.ToLower().Contains(arama));
            }

            if (!string.IsNullOrWhiteSpace(category) &&
                !category.Equals("all", StringComparison.OrdinalIgnoreCase))
            {
                var kategori = category.Trim().ToLower();

                query = query.Where(a =>
                    a.Category.Name.ToLower() == kategori);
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
                    CategoryId = a.CategoryId,
                    CategoryName = a.Category.Name
                })
                .ToListAsync();
        }

        // ID ile duyuru getir
        public async Task<AnnouncementDto?> IdIleGetirAsync(int id)
        {
            return await _context.Announcements
                .AsNoTracking()
                .Where(a => a.Id == id && !a.IsDeleted)
                .Select(a => new AnnouncementDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    Content = a.Content,
                    CreatedAt = a.CreatedAt,
                    IsActive = a.IsActive,
                    CategoryId = a.CategoryId,
                    CategoryName = a.Category.Name
                })
                .FirstOrDefaultAsync();
        }

        // Yeni duyuru ekle
        public async Task<AnnouncementDto> DuyuruEkleAsync(
            CreateAnnouncementDto createDto)
        {
            var kategori = await _context.Categories
                .FirstOrDefaultAsync(c =>
                    c.Id == createDto.CategoryId &&
                    c.IsActive &&
                    !c.IsDeleted);

            if (kategori == null)
            {
                throw new ArgumentException(
                    "Kategori bulunamadı veya aktif değil.");
            }

            var announcement = new Announcement
            {
                Title = createDto.Title.Trim(),
                Content = createDto.Content.Trim(),
                CreatedAt = DateTime.UtcNow,
                IsActive = createDto.IsActive,
                CategoryId = kategori.Id,
                IsDeleted = false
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
                CategoryId = kategori.Id,
                CategoryName = kategori.Name
            };
        }
    }
}
