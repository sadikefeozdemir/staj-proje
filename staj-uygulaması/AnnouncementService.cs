using System;
using System.Collections.Generic;

namespace staj_uygulamasi
{
    public class AnnouncementService : IAnnouncementService
    {
        private static readonly List<AnnouncementDto> _announcements = new();
        private static int _nextId = 1;

        public List<AnnouncementDto> GetAll()
        {
            return _announcements;
        }

        public void Add(CreateAnnouncementDto createDto)
        {
            var announcement = new AnnouncementDto
            {
                Id = _nextId++,
                Title = createDto.Title,
                Content = createDto.Content,
                CreatedAt = DateTime.Now,
                IsActive = createDto.IsActive
            };

            _announcements.Add(announcement);
        }
    }
}