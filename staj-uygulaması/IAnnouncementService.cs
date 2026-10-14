namespace staj_uygulamasi
{
    public interface IAnnouncementService
    {
        List<AnnouncementDto> GetAll();
        void Add(CreateAnnouncementDto createDto);

    }
}
