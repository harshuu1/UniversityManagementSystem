using System;
using System.Collections.Generic;

namespace Entities.Models.LibraryCirculation
{
    /// <summary>
    /// Represents the data model for LibraryCirculation entity.
    /// </summary>
    public class LibraryCirculationModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Issuerefno text value.
        /// </summary>
        public string Issuerefno { get; set; }

        /// <summary>
        /// Gets or sets the Librarybookid identifier from LibraryBook.
        /// </summary>
        public Int32 Librarybookid { get; set; }

        /// <summary>
        /// Gets or sets the Librarybookid display value from LibraryBook.
        /// </summary>
        public string? Librarybookid_LibraryBook { get; set; }

        /// <summary>
        /// Gets or sets the Bookcopyid identifier from LibraryBookCopy.
        /// </summary>
        public Int32 Bookcopyid { get; set; }

        /// <summary>
        /// Gets or sets the Bookcopyid display value from LibraryBookCopy.
        /// </summary>
        public string? Bookcopyid_LibraryBookCopy { get; set; }

        /// <summary>
        /// Gets or sets the Studentid identifier from StudentProfile.
        /// </summary>
        public Int32 Studentid { get; set; }

        /// <summary>
        /// Gets or sets the Studentid display value from StudentProfile.
        /// </summary>
        public string? Studentid_StudentProfile { get; set; }

        /// <summary>
        /// Gets or sets the Issuedate date/time value.
        /// </summary>
        public DateOnly Issuedate { get; set; }

        /// <summary>
        /// Gets or sets the Duedate date/time value.
        /// </summary>
        public DateOnly Duedate { get; set; }

        /// <summary>
        /// Gets or sets the Returndate date/time value.
        /// </summary>
        public DateOnly? Returndate { get; set; }

        /// <summary>
        /// Gets or sets the Overduedays value.
        /// </summary>
        public int? Overduedays { get; set; }

        /// <summary>
        /// Gets or sets the Dailyfinerate money value.
        /// </summary>
        public decimal? Dailyfinerate { get; set; }

        /// <summary>
        /// Gets or sets the Fineamount money value.
        /// </summary>
        public decimal? Fineamount { get; set; }

        /// <summary>
        /// Gets or sets the Circulationstatus text value.
        /// </summary>
        public string Circulationstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for LibraryCirculation entity with related data and hierarchical information.
    /// </summary>
    public class LibraryCirculationReferenceResponse
    {

        /// <summary>
        /// Gets or sets the LibraryCirculation identifier.
        /// </summary>
        public Int32 LibraryCirculationId { get; set; }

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
        /// Gets or sets the comma-separated names from LibraryCirculation.
        /// </summary>
      public string LibraryCirculationNames { get; set; }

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
