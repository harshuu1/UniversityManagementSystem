using DTOs;
namespace DTOs.StudentProfile.CardView
{
    public class StudentProfileCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Studentidcode
        /// </summary>
        public string Studentidcode { get; set; }

        /// <summary>
        /// Fullname
        /// </summary>
        public string Fullname { get; set; }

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
        /// Programid
        /// </summary>
        public Int32 Programid { get; set; }

        /// <summary>
        /// Programid_AcademicProgramIds
        /// </summary>
        public string? Programid_AcademicProgramIds { get; set; }

        /// <summary>
        /// Programid_AcademicProgramIds
        /// </summary>
        public string? Programid_AcademicProgram { get; set; }

        /// <summary>
        /// Admissionsessionid
        /// </summary>
        public Int32 Admissionsessionid { get; set; }

        /// <summary>
        /// Admissionsessionid_AcademicSessionIds
        /// </summary>
        public string? Admissionsessionid_AcademicSessionIds { get; set; }

        /// <summary>
        /// Admissionsessionid_AcademicSessionIds
        /// </summary>
        public string? Admissionsessionid_AcademicSession { get; set; }

        /// <summary>
        /// Currentsemester
        /// </summary>
        public int Currentsemester { get; set; }

        /// <summary>
        /// Enrollmentstatus
        /// </summary>
        public string Enrollmentstatus { get; set; }

        /// <summary>
        /// Admissioncategory
        /// </summary>
        public string Admissioncategory { get; set; }

        /// <summary>
        /// Email
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Phonenumber
        /// </summary>
        public string Phonenumber { get; set; }

        /// <summary>
        /// Guardianname
        /// </summary>
        public string? Guardianname { get; set; }

        /// <summary>
        /// Guardianphone
        /// </summary>
        public string? Guardianphone { get; set; }

        /// <summary>
        /// Idcardbarcode
        /// </summary>
        public string? Idcardbarcode { get; set; }

        /// <summary>
        /// Studentphoto
        /// </summary>
        public byte[]? Studentphoto { get; set; }
        public string? StudentphotoImageBase64 { get; set; }

        /// <summary>
        /// Disciplinaryflag
        /// </summary>
        public bool? Disciplinaryflag { get; set; }

        /// <summary>
        /// Feeconcessionnotes
        /// </summary>
        public string? Feeconcessionnotes { get; set; }

        /// <summary>
        /// Isalumni
        /// </summary>
        public bool? Isalumni { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
