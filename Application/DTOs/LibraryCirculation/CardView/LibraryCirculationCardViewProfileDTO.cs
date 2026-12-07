using DTOs;
namespace DTOs.LibraryCirculation.CardView
{
    public class LibraryCirculationCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Issuerefno
        /// </summary>
        public string Issuerefno { get; set; }

        /// <summary>
        /// Librarybookid
        /// </summary>
        public Int32 Librarybookid { get; set; }

        /// <summary>
        /// Librarybookid_LibraryBookIds
        /// </summary>
        public string? Librarybookid_LibraryBookIds { get; set; }

        /// <summary>
        /// Librarybookid_LibraryBookIds
        /// </summary>
        public string? Librarybookid_LibraryBook { get; set; }

        /// <summary>
        /// Bookcopyid
        /// </summary>
        public Int32 Bookcopyid { get; set; }

        /// <summary>
        /// Bookcopyid_LibraryBookCopyIds
        /// </summary>
        public string? Bookcopyid_LibraryBookCopyIds { get; set; }

        /// <summary>
        /// Bookcopyid_LibraryBookCopyIds
        /// </summary>
        public string? Bookcopyid_LibraryBookCopy { get; set; }

        /// <summary>
        /// Studentid
        /// </summary>
        public Int32 Studentid { get; set; }

        /// <summary>
        /// Studentid_StudentProfileIds
        /// </summary>
        public string? Studentid_StudentProfileIds { get; set; }

        /// <summary>
        /// Studentid_StudentProfileIds
        /// </summary>
        public string? Studentid_StudentProfile { get; set; }

        /// <summary>
        /// Issuedate
        /// </summary>
        public DateOnly Issuedate { get; set; }

        /// <summary>
        /// Duedate
        /// </summary>
        public DateOnly Duedate { get; set; }

        /// <summary>
        /// Returndate
        /// </summary>
        public DateOnly? Returndate { get; set; }

        /// <summary>
        /// Overduedays
        /// </summary>
        public int? Overduedays { get; set; }

        /// <summary>
        /// Dailyfinerate
        /// </summary>
        public decimal? Dailyfinerate { get; set; }

        /// <summary>
        /// Fineamount
        /// </summary>
        public decimal? Fineamount { get; set; }

        /// <summary>
        /// Circulationstatus
        /// </summary>
        public string Circulationstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
