using System;

namespace EgitimPortali.API.DTOs
{
    public class EventDetailDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string LocationType { get; set; }
        public int Quota { get; set; }
    }
}