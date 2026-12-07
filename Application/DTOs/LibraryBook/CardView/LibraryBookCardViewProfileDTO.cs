using DTOs;
namespace DTOs.LibraryBook.CardView
{
    public class LibraryBookCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Isbnnumber
        /// </summary>
        public string Isbnnumber { get; set; }

        /// <summary>
        /// Booktitle
        /// </summary>
        public string Booktitle { get; set; }

        /// <summary>
        /// Plantid
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Plantid_CampusIds
        /// </summary>
        public string? Plantid_CampusIds { get; set; }

        /// <summary>
        /// Plantid_CampusIds
        /// </summary>
        public string? Plantid_Campus { get; set; }

        /// <summary>
        /// Departmentid
        /// </summary>
        public Int32? Departmentid { get; set; }

        /// <summary>
        /// Departmentid_DepartmentIds
        /// </summary>
        public string? Departmentid_DepartmentIds { get; set; }

        /// <summary>
        /// Departmentid_DepartmentIds
        /// </summary>
        public string? Departmentid_Department { get; set; }

        /// <summary>
        /// Authorname
        /// </summary>
        public string Authorname { get; set; }

        /// <summary>
        /// Publishername
        /// </summary>
        public string? Publishername { get; set; }

        /// <summary>
        /// Totalcopies
        /// </summary>
        public int Totalcopies { get; set; }

        /// <summary>
        /// Isdigitalavailable
        /// </summary>
        public bool? Isdigitalavailable { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
