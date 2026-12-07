using DTOs;
namespace DTOs.LibraryBookCopy.CardView
{
    public class LibraryBookCopyCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Accessionnumber
        /// </summary>
        public string Accessionnumber { get; set; }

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
        /// Shelflocation
        /// </summary>
        public string Shelflocation { get; set; }

        /// <summary>
        /// Copybarcode
        /// </summary>
        public string? Copybarcode { get; set; }

        /// <summary>
        /// Copystatus
        /// </summary>
        public string Copystatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
