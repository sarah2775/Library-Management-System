namespace LMSystem.Models
{
    public class PublicationIndexViewModel
    {
        public IEnumerable<Publication> Publications { get; set; } = new List<Publication>();
        public PublicationType Type { get; set; }
        public string? SearchString { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }
}
