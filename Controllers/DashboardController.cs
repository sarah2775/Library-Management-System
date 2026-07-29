using LMSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace LMSystem.Controllers
{
    public class DashboardController : Controller
    {
        // NOTE: matches the tutorial's hardcoded connection string approach.
        // The book count queries Books13 (not "Books") because that's the table the
        // EF-managed Books module (from the Borrow/Return session) actually writes to.
        private readonly string _connectionString =
            "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=LMS;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";

        public IActionResult Index()
        {
            var model = new DashboardModel();

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                // Count Students
                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Students", connection))
                {
                    model.TotalStudents = (int)cmd.ExecuteScalar();
                }

                // Count Books
                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Books13", connection))
                {
                    model.TotalBooks = (int)cmd.ExecuteScalar();
                }

                // Count Librarians
                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Librarians", connection))
                {
                    model.TotalLibrarians = (int)cmd.ExecuteScalar();
                }

                // Count Publications (Newspapers + Magazines)
                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Publications", connection))
                {
                    model.TotalPublications = (int)cmd.ExecuteScalar();
                }

                // Books: available vs. currently borrowed (feeds the donut chart)
                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Books13 WHERE IsAvailable = 1", connection))
                {
                    model.AvailableBooks = (int)cmd.ExecuteScalar();
                }
                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Books13 WHERE IsAvailable = 0", connection))
                {
                    model.BorrowedBooks = (int)cmd.ExecuteScalar();
                }

                // Publications mix: Newspapers vs. Magazines (feeds the third chart)
                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Publications WHERE Type = 0", connection))
                {
                    model.NewspaperCount = (int)cmd.ExecuteScalar();
                }
                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Publications WHERE Type = 1", connection))
                {
                    model.MagazineCount = (int)cmd.ExecuteScalar();
                }

                // Borrow activity for each of the last 7 days (feeds the line chart)
                var borrowsByDay = new Dictionary<DateTime, int>();
                using (var cmd = new SqlCommand(
                    @"SELECT CAST(BorrowDate AS DATE) AS Day, COUNT(*) AS Cnt
                      FROM BorrowRecords13
                      WHERE BorrowDate >= DATEADD(day, -6, CAST(GETDATE() AS DATE))
                      GROUP BY CAST(BorrowDate AS DATE)", connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        borrowsByDay[reader.GetDateTime(0)] = reader.GetInt32(1);
                    }
                }

                // Return activity for each of the last 7 days (second line series)
                var returnsByDay = new Dictionary<DateTime, int>();
                using (var cmd = new SqlCommand(
                    @"SELECT CAST(ReturnDate AS DATE) AS Day, COUNT(*) AS Cnt
                      FROM BorrowRecords13
                      WHERE ReturnDate IS NOT NULL AND ReturnDate >= DATEADD(day, -6, CAST(GETDATE() AS DATE))
                      GROUP BY CAST(ReturnDate AS DATE)", connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        returnsByDay[reader.GetDateTime(0)] = reader.GetInt32(1);
                    }
                }

                for (int i = 6; i >= 0; i--)
                {
                    var day = DateTime.Today.AddDays(-i);
                    model.BorrowTrendLabels.Add(day.ToString("ddd"));
                    model.BorrowTrendCounts.Add(borrowsByDay.TryGetValue(day, out var b) ? b : 0);
                    model.ReturnTrendCounts.Add(returnsByDay.TryGetValue(day, out var r) ? r : 0);
                }
            }

            return View(model);
        }
    }
}
