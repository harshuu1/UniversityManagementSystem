using System;
using System.Collections.Generic;

namespace Entities.Models.StudentProfile
{
    /// <summary>
    /// Represents the data model for StudentProfile entity.
    /// </summary>
    public class StudentProfileModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Studentidcode text value.
        /// </summary>
        public string Studentidcode { get; set; }

        /// <summary>
        /// Gets or sets the Fullname text value.
        /// </summary>
        public string Fullname { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from Campus.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from Campus.
        /// </summary>
        public string? Plantid_Campus { get; set; }

        /// <summary>
        /// Gets or sets the Departmentid identifier from Department.
        /// </summary>
        public Int32 Departmentid { get; set; }

        /// <summary>
        /// Gets or sets the Departmentid display value from Department.
        /// </summary>
        public string? Departmentid_Department { get; set; }

        /// <summary>
        /// Gets or sets the Programid identifier from AcademicProgram.
        /// </summary>
        public Int32 Programid { get; set; }

        /// <summary>
        /// Gets or sets the Programid display value from AcademicProgram.
        /// </summary>
        public string? Programid_AcademicProgram { get; set; }

        /// <summary>
        /// Gets or sets the Admissionsessionid identifier from AcademicSession.
        /// </summary>
        public Int32 Admissionsessionid { get; set; }

        /// <summary>
        /// Gets or sets the Admissionsessionid display value from AcademicSession.
        /// </summary>
        public string? Admissionsessionid_AcademicSession { get; set; }

        /// <summary>
        /// Gets or sets the Currentsemester value.
        /// </summary>
        public int Currentsemester { get; set; }

        /// <summary>
        /// Gets or sets the Enrollmentstatus text value.
        /// </summary>
        public string Enrollmentstatus { get; set; }

        /// <summary>
        /// Gets or sets the Admissioncategory text value.
        /// </summary>
        public string Admissioncategory { get; set; }

        /// <summary>
        /// Gets or sets the Email text value.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the Phonenumber text value.
        /// </summary>
        public string Phonenumber { get; set; }

        /// <summary>
        /// Gets or sets the Guardianname text value.
        /// </summary>
        public string? Guardianname { get; set; }

        /// <summary>
        /// Gets or sets the Guardianphone text value.
        /// </summary>
        public string? Guardianphone { get; set; }

        /// <summary>
        /// Gets or sets the Idcardbarcode barcode value.
        /// </summary>
        public string? Idcardbarcode { get; set; }

        /// <summary>
        /// Gets or sets the Studentphoto image as Base64 encoded string.
        /// </summary>
        public string? StudentphotoImageBase64 { get; set; }

        /// <summary>
        /// Gets or sets the Studentphoto image as byte array.
        /// </summary>
        public byte[]? Studentphoto { get; set; }

        /// <summary>
        /// Gets or sets the Disciplinaryflag boolean value.
        /// </summary>
        public bool Disciplinaryflag { get; set; }

        /// <summary>
        /// Gets or sets the Feeconcessionnotes text value.
        /// </summary>
        public string? Feeconcessionnotes { get; set; }

        /// <summary>
        /// Gets or sets the Isalumni boolean value.
        /// </summary>
        public bool Isalumni { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for StudentProfile entity with related data and hierarchical information.
    /// </summary>
    public class StudentProfileReferenceResponse
    {

        /// <summary>
        /// Gets or sets the StudentProfile identifier.
        /// </summary>
        public Int32 StudentProfileId { get; set; }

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
        /// Gets or sets the comma-separated names from StudentProfile.
        /// </summary>
      public string StudentProfileNames { get; set; }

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
