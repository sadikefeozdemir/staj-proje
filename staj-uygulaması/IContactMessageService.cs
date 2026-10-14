namespace staj_uygulamasi
{
    public interface IContactMessageService
    {
        List<ContactMessageDto> GetAll();
        void Add(CreateContactMessageDto createDto);
    }
}
