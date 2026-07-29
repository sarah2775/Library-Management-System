namespace LMSystem.Models
{
    public class DashboardModel
    {
        public int TotalStudents { get; set; }
        public int TotalBooks { get; set; }
        public int TotalLibrarians { get; set; }
        public int TotalPublications { get; set; }

        // Books availability, powers the dashboard donut chart
        public int AvailableBooks { get; set; }
        public int BorrowedBooks { get; set; }

        // Borrow activity over the last 7 days, powers the dashboard line chart
        public List<string> BorrowTrendLabels { get; set; } = new();
        public List<int> BorrowTrendCounts { get; set; } = new();
        public List<int> ReturnTrendCounts { get; set; } = new();

        // Publications mix (Newspaper vs. Magazine), powers the third chart
        public int NewspaperCount { get; set; }
        public int MagazineCount { get; set; }
    }
}
