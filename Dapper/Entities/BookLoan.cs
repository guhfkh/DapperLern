using DapperIntro.Entities;

namespace DapperLern.Entities
{
    public class BookLoan
    {
        public int BookId { get; set; }
        public int VisitorId { get; set; }

        public Visitor Visitor { get; set; }
        public Book Book { get; set; }

        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
