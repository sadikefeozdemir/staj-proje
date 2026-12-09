using System;
using System.Threading.Tasks;
using EgitimPortali.API.DTOs;
using EgitimPortali.Core;
using EgitimPortali.Core.Models;

namespace EgitimPortali.API.Services
{
    public interface IEventService
    {
        Task<PagedResponse<EventListDto>> TumEtkinlikleriGetirAsync(
            string? search = null,
            int? categoryId = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string? sortBy = "date",
            string? sortOrder = "asc",
            int page = 1,
            int pageSize = 20);

        Task<Event?> IdIleGetirAsync(int id);

        Task<EventDetailDto?> SlugIleGetirAsync(string slug);

        Task<EventDetailDto> EtkinlikEkleAsync(EventCreateDto dto);

        Task<bool> EtkinlikGuncelleAsync(int id, EventUpdateDto dto);
    }
}
