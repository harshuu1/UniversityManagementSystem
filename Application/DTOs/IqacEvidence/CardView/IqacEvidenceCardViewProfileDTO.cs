using DTOs;
namespace DTOs.IqacEvidence.CardView
{
    public class IqacEvidenceCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Evidencecode
        /// </summary>
        public string Evidencecode { get; set; }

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
        /// Criterionid
        /// </summary>
        public Int32 Criterionid { get; set; }

        /// <summary>
        /// Criterionid_IqacCriterionIds
        /// </summary>
        public string? Criterionid_IqacCriterionIds { get; set; }

        /// <summary>
        /// Criterionid_IqacCriterionIds
        /// </summary>
        public string? Criterionid_IqacCriterion { get; set; }

        /// <summary>
        /// Academicsessionid
        /// </summary>
        public Int32 Academicsessionid { get; set; }

        /// <summary>
        /// Academicsessionid_AcademicSessionIds
        /// </summary>
        public string? Academicsessionid_AcademicSessionIds { get; set; }

        /// <summary>
        /// Academicsessionid_AcademicSessionIds
        /// </summary>
        public string? Academicsessionid_AcademicSession { get; set; }

        /// <summary>
        /// Achievedmetricvalue
        /// </summary>
        public decimal Achievedmetricvalue { get; set; }

        /// <summary>
        /// Complianceprogress
        /// </summary>
        public float? Complianceprogress { get; set; }

        /// <summary>
        /// Verificationstatus
        /// </summary>
        public string Verificationstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
