using DTOs;
namespace DTOs.AcademicProgram.CardView
{
    public class AcademicProgramCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Programcode
        /// </summary>
        public string Programcode { get; set; }

        /// <summary>
        /// Programname
        /// </summary>
        public string Programname { get; set; }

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
        /// Degreelevel
        /// </summary>
        public string Degreelevel { get; set; }

        /// <summary>
        /// Durationsemesters
        /// </summary>
        public int Durationsemesters { get; set; }

        /// <summary>
        /// Totalcreditsrequired
        /// </summary>
        public int Totalcreditsrequired { get; set; }

        /// <summary>
        /// Minattendancepercent
        /// </summary>
        public decimal Minattendancepercent { get; set; }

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
