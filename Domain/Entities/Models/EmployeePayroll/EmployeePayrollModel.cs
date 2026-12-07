using System;
using System.Collections.Generic;

namespace Entities.Models.EmployeePayroll
{
    /// <summary>
    /// Represents the data model for EmployeePayroll entity.
    /// </summary>
    public class EmployeePayrollModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Payslipcode text value.
        /// </summary>
        public string Payslipcode { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from Campus.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from Campus.
        /// </summary>
        public string? Plantid_Campus { get; set; }

        /// <summary>
        /// Gets or sets the Facultyorstaffid identifier from FacultyMember.
        /// </summary>
        public Int32 Facultyorstaffid { get; set; }

        /// <summary>
        /// Gets or sets the Facultyorstaffid display value from FacultyMember.
        /// </summary>
        public string? Facultyorstaffid_FacultyMember { get; set; }

        /// <summary>
        /// Gets or sets the Paymonth text value.
        /// </summary>
        public string Paymonth { get; set; }

        /// <summary>
        /// Gets or sets the Basicpay money value.
        /// </summary>
        public decimal Basicpay { get; set; }

        /// <summary>
        /// Gets or sets the Hraallowance money value.
        /// </summary>
        public decimal Hraallowance { get; set; }

        /// <summary>
        /// Gets or sets the Daallowance money value.
        /// </summary>
        public decimal Daallowance { get; set; }

        /// <summary>
        /// Gets or sets the Taxdeduction money value.
        /// </summary>
        public decimal Taxdeduction { get; set; }

        /// <summary>
        /// Gets or sets the Pfdeduction money value.
        /// </summary>
        public decimal Pfdeduction { get; set; }

        /// <summary>
        /// Gets or sets the Netsalary money value.
        /// </summary>
        public decimal? Netsalary { get; set; }

        /// <summary>
        /// Gets or sets the Payrollstatus text value.
        /// </summary>
        public string Payrollstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for EmployeePayroll entity with related data and hierarchical information.
    /// </summary>
    public class EmployeePayrollReferenceResponse
    {

        /// <summary>
        /// Gets or sets the EmployeePayroll identifier.
        /// </summary>
        public Int32 EmployeePayrollId { get; set; }

        /// <summary>
        /// Gets or sets the parent identifier for hierarchical relationships.
        /// </summary>
       public Int32 ParentIdColumn { get; set; }

        /// <summary>
        /// Gets or sets the list of document names associated with this entity.
        /// </summary>
       public List<string> DocumentName { get; set; } = new();

        /// <summary>
        /// Gets or sets a value indicating whether this is a parent table.
        /// </summary>
       public bool IsParentTable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this entity has child references.
        /// </summary>
       public bool HasChildReferences { get; set; }

        /// <summary>
        /// Gets or sets the list of child table names.
        /// </summary>
       public List<string> ChildTableNames { get; set; } = new();

        /// <summary>
        /// Gets or sets the comma-separated names from .
        /// </summary>
      public string Names { get; set; }

        /// <summary>
        /// Gets or sets the comma-separated names from EmployeePayroll.
        /// </summary>
      public string EmployeePayrollNames { get; set; }

        /// <summary>
        /// Gets or sets the dictionary mapping table names to their associated name lists.
        /// </summary>
       public Dictionary<string, List<string>> NamesByTable { get; set; } = new();

        /// <summary>
        /// Gets or sets the dictionary mapping table names to their additional item counts.
        /// </summary>
       public Dictionary<string, int> MoreCountByTable { get; set; } = new();
        /// <summary>
        /// Gets or sets the dictionary that maps each related table name to the list of parent field names
        /// </summary>
       public Dictionary<string, List<string>> ParentFieldByTable { get; set; } = new();
        /// <summary>
        /// Gets or sets the dictionary that maps each related table name to the display column name
        /// </summary>
       public Dictionary<string, string> DisplayColumnByTable { get; set; }
    }
}
