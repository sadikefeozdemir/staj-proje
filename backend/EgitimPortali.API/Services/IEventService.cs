using System;
using System.Threading.Tasks;
using EgitimPortali.API.DTOs;
using EgitimPortali.Core;

namespace EgitimPortali.API.Services
{
    public interface IEventService
    {
        Task<PagedResponse<EventListDto>> TumEtkinlikleriGetirAsync(string? search, int? categoryId, DateTime? fromDate, DateTime? toDate, string? sortBy, string? sortOrder, int page, int pageSize);
        Task<EventDetailDto?> SlugIleGetirAsync(string slug);
        Task<EventDetailDto> EtkinlikEkleAsync(EventCreateDto dto);
        Task<bool> EtkinlikGuncelleAsync(int id, EventUpdateDto dto);
    }
}