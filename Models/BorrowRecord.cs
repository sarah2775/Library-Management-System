using System.ComponentModel.DataAnnotations;

namespace LMSystem.Models
{
    public class BorrowRecord
    {
        public int BorrowRecordId { get; set; }

        public int BookId { get; set; }
        public Book? Book { get; set; }

        [Required]
        public string? BorrowerName { get; set; }

        [Required]
        public string? BorrowerEmail { get; set; }

        [Required]
        public string? Phone { get; set; }

        public DateTime BorrowDate { get; set; }

        public DateTime? ReturnDate { get; set; }
    }
}
