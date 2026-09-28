public class Announcement
{
    private String title;
    private String content;
    private DateTime publishDate;
    public int Id { get; private set; }
    
    public String Title
    {
        get { return title; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Duyuru başlığı boş bırakılamaz.");
            }
            if(value.Length > 100)
            {
                throw new ArgumentException("Duyuru başlığı 100 karakterden uzun olamaz.");
            }
            title = value;
        }
    }
    public String Content
    {
        get { return content; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Duyuru içeriği boş bırakılamaz.");
            }
            if (value.Length < 10)
            {
                throw new ArgumentException("Duyuru içeriği en az 10 karakter olmalıdır.");
            }
            content = value;
        }
    }
    public DateTime PublishDate
    {
        get { return publishDate; }
        set
        {
            if (value < DateTime.Now.Date)
            {
                throw new ArgumentException("Yayınlanma tarihi geçmiş bir tarih olamaz.");
            }
            publishDate = value;
        }
    }
    public bool IsActive { get; private set; }
    public bool IsDeleted { get; private set; }
    
    public Announcement(int id)
    {
        Id = id;
        PublishDate = DateTime.Now;
        IsActive = true;
        IsDeleted = false;
        
    }
}