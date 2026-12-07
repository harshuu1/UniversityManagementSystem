using DTOs;
namespace DTOs.FacultyMember.CardView
{
    public class FacultyMemberCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Facultycode
        /// </summary>
        public string Facultycode { get; set; }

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
        /// Designationid
        /// </summary>
        public Int32 Designationid { get; set; }

        /// <summary>
        /// Designationid_DesignationIds
        /// </summary>
        public string? Designationid_DesignationIds { get; set; }

        /// <summary>
        /// Designationid_DesignationIds
        /// </summary>
        public string? Designationid_Designation { get; set; }

        /// <summary>
        /// Highestqualification
        /// </summary>
        public string Highestqualification { get; set; }

        /// <summary>
        /// Email
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Weeklyteachinghours
        /// </summary>
        public decimal Weeklyteachinghours { get; set; }

        /// <summary>
        /// Assignedsubjects
        /// </summary>
        public string? Assignedsubjects { get; set; }

        /// <summary>
        /// Assignedsubjects_AcademicSubjectIds
        /// </summary>
        public string? Assignedsubjects_AcademicSubjectIds { get; set; }

        /// <summary>
        /// Assignedsubjects_AcademicSubjectIds
        /// </summary>
        public string? Assignedsubjects_AcademicSubject { get; set; }

        /// <summary>
        /// Publicationscount
        /// </summary>
        public int? Publicationscount { get; set; }

        /// <summary>
        /// Appraisalrating
        /// </summary>
        public int? Appraisalrating { get; set; }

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
