using DTOs;
namespace DTOs.CurriculumSubject.CardView
{
    public class CurriculumSubjectCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Mappingcode
        /// </summary>
        public string Mappingcode { get; set; }

        /// <summary>
        /// Subjectid
        /// </summary>
        public Int32 Subjectid { get; set; }

        /// <summary>
        /// Subjectid_AcademicSubjectIds
        /// </summary>
        public string? Subjectid_AcademicSubjectIds { get; set; }

        /// <summary>
        /// Subjectid_AcademicSubjectIds
        /// </summary>
        public string? Subjectid_AcademicSubject { get; set; }

        /// <summary>
        /// Semesternumber
        /// </summary>
        public int Semesternumber { get; set; }

        /// <summary>
        /// Creditsassigned
        /// </summary>
        public decimal Creditsassigned { get; set; }

        /// <summary>
        /// Ismandatorycore
        /// </summary>
        public bool? Ismandatorycore { get; set; }

        /// <summary>
        /// Prerequisitecode
        /// </summary>
        public string? Prerequisitecode { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to Curriculum.
        /// </summary>
        public Int32 CurriculumId { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
