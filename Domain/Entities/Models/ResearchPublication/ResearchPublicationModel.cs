using System;
using System.Collections.Generic;

namespace Entities.Models.ResearchPublication
{
    /// <summary>
    /// Represents the data model for ResearchPublication entity.
    /// </summary>
    public class ResearchPublicationModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Publicationcode text value.
        /// </summary>
        public string Publicationcode { get; set; }

        /// <summary>
        /// Gets or sets the Papertitle text value.
        /// </summary>
        public string Papertitle { get; set; }

        /// <summary>
        /// Gets or sets the Facultyid identifier from FacultyMember.
        /// </summary>
        public Int32 Facultyid { get; set; }

        /// <summary>
        /// Gets or sets the Facultyid display value from FacultyMember.
        /// </summary>
        public string? Facultyid_FacultyMember { get; set; }

        /// <summary>
        /// Gets or sets the Researchprojectid identifier from ResearchProject.
        /// </summary>
        public Int32? Researchprojectid { get; set; }

        /// <summary>
        /// Gets or sets the Researchprojectid display value from ResearchProject.
        /// </summary>
        public string? Researchprojectid_ResearchProject { get; set; }

        /// <summary>
        /// Gets or sets the Publicationtype text value.
        /// </summary>
        public string Publicationtype { get; set; }

        /// <summary>
        /// Gets or sets the Impactfactor decimal value.
        /// </summary>
        public decimal? Impactfactor { get; set; }

        /// <summary>
        /// Gets or sets the Doilink value.
        /// </summary>
        public string? Doilink { get; set; }
        /// <summary>
        /// Gets or sets the Doilink values from .
        /// </summary>
        public string? Doilink_ { get; set; }

        /// <summary>
        /// Gets or sets the Publisheddate date/time value.
        /// </summary>
        public DateOnly Publisheddate { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for ResearchPublication entity with related data and hierarchical information.
    /// </summary>
    public class ResearchPublicationReferenceResponse
    {

        /// <summary>
        /// Gets or sets the ResearchPublication identifier.
        /// </summary>
        public Int32 ResearchPublicationId { get; set; }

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
        /// Gets or sets the comma-separated names from ResearchPublication.
        /// </summary>
      public string ResearchPublicationNames { get; set; }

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
