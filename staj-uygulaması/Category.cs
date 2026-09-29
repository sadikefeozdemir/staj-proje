namespace EtkinlikProjesi
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }

        public Category()
        {
            IsActive = true;
            IsDeleted = false;
        }
    }
}