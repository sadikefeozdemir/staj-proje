public class Announcement
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public DateTime PublishDate { get; set; }
    public bool IsActive { get; set; }
    public string PriorityLevel { get; set; }
    public bool IsDeleted { get; set; }
    public Announcement()
    {
        PublishDate = DateTime.Now;
        IsActive = true;
        IsDeleted = false;
    }
}