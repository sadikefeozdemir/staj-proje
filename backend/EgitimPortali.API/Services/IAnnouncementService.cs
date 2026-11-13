using System.Collections.Generic;
using System.Threading.Tasks;
using EgitimPortali.API.DTOs;

namespace EgitimPortali.API.Services
{
    public interface IAnnouncementService
    {
        Task<List<AnnouncementDto>> TumDuyurulariGetirAsync(string? search = null, string? category = null);

        Task<AnnouncementDto?> IdIleGetirAsync(int id);

        Task<AnnouncementDto> DuyuruEkleAsync(CreateAnnouncementDto createDto);
    }
}