using System;

namespace EgitimPortali.API.DTOs
{
    public class EventCreateDto
    {
        public string Title { get; set; }
        public string Slug { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public string LocationType { get; set; }
        public int CategoryId { get; set; }
    }
}