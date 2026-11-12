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

        public async Task<List<AnnouncementDto>> TumDuyurulariGetirAsync()
        {
            return await _context.Announcements
                .AsNoTracking()
                .OrderByDescending(a => a.Id)
                .Select(a => new AnnouncementDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    Content = a.Content,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                })
                .ToListAsync();
        }

        public async Task DuyuruEkleAsync(CreateAnnouncementDto createDto)
        {
            var announcement = new Announcement
            {
                Title = createDto.Title,
                Content = createDto.Content,
                CategoryId = 1
            };

            await _context.Announcements.AddAsync(announcement);
            await _context.SaveChangesAsync();
        }
    }
}