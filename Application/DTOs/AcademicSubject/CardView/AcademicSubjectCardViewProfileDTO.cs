using DTOs;
namespace DTOs.AcademicSubject.CardView
{
    public class AcademicSubjectCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Coursecode
        /// </summary>
        public string Coursecode { get; set; }

        /// <summary>
        /// Subjectname
        /// </summary>
        public string Subjectname { get; set; }

        /// <summary>
        /// Departmentid
        /// </summary>
        public Int32 Departmentid { get; set; }

        /// <summary>
        /// Departmentid_DepartmentIds
        /// </summary>
        public string? Departmentid_DepartmentIds { get; set; }

        /// <summary>
        /// Departmentid_DepartmentIds
        /// </summary>
        public string? Departmentid_Department { get; set; }

        /// <summary>
        /// Subjecttype
        /// </summary>
        public string Subjecttype { get; set; }

        /// <summary>
        /// Credits
        /// </summary>
        public decimal Credits { get; set; }

        /// <summary>
        /// Maxinternalmarks
        /// </summary>
        public decimal Maxinternalmarks { get; set; }

        /// <summary>
        /// Maxexternalmarks
        /// </summary>
        public decimal Maxexternalmarks { get; set; }

        /// <summary>
        /// Passingmarks
        /// </summary>
        public decimal Passingmarks { get; set; }

        /// <summary>
        /// Iselective
        /// </summary>
        public bool? Iselective { get; set; }

        /// <summary>
        /// Isactive
        /// </summary>
        public bool? Isactive { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
