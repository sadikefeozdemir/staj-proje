using System;

namespace EgitimPortali.API.DTOs
{
    public class EventListDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public DateTime StartDate { get; set; }
        public string LocationType { get; set; }
    }
}