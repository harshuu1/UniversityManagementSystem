using DTOs;
namespace DTOs.EmployeePayroll.CardView
{
    public class EmployeePayrollCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Payslipcode
        /// </summary>
        public string Payslipcode { get; set; }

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
        /// Facultyorstaffid
        /// </summary>
        public Int32 Facultyorstaffid { get; set; }

        /// <summary>
        /// Facultyorstaffid_FacultyMemberIds
        /// </summary>
        public string? Facultyorstaffid_FacultyMemberIds { get; set; }

        /// <summary>
        /// Facultyorstaffid_FacultyMemberIds
        /// </summary>
        public string? Facultyorstaffid_FacultyMember { get; set; }

        /// <summary>
        /// Paymonth
        /// </summary>
        public string Paymonth { get; set; }

        /// <summary>
        /// Basicpay
        /// </summary>
        public decimal Basicpay { get; set; }

        /// <summary>
        /// Hraallowance
        /// </summary>
        public decimal Hraallowance { get; set; }

        /// <summary>
        /// Daallowance
        /// </summary>
        public decimal Daallowance { get; set; }

        /// <summary>
        /// Taxdeduction
        /// </summary>
        public decimal Taxdeduction { get; set; }

        /// <summary>
        /// Pfdeduction
        /// </summary>
        public decimal Pfdeduction { get; set; }

        /// <summary>
        /// Netsalary
        /// </summary>
        public decimal? Netsalary { get; set; }

        /// <summary>
        /// Payrollstatus
        /// </summary>
        public string Payrollstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
