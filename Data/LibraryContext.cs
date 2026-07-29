using LMSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LMSystem.Data
{
    // NOTE: Only Books/BorrowRecords are EF-managed (from the Borrow/Return session).
    // Students, Librarians, and Login are handled with raw ADO.NET (SqlConnection/SqlCommand)
    // against tables created manually via sql/setup_students_librarians_login.sql,
    // matching how the instructor built those modules.
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }

        public DbSet<Book> Books13 { get; set; } = null!;
        public DbSet<BorrowRecord> BorrowRecords13 { get; set; } = null!;
        public DbSet<Publication> Publications { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BorrowRecord>()
                .HasOne(br => br.Book)
                .WithMany(b => b.BorrowRecords)
                .HasForeignKey(br => br.BookId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
