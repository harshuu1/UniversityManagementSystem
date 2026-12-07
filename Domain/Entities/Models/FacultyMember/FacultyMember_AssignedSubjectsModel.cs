using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models.FacultyMember
{
    /// <summary>
    /// Represents the mapping model for FacultyMember and AssignedSubjects checkbox relationship.
    /// </summary>
    public class FacultyMember_AssignedSubjectsModel
    {
        /// <summary>
        /// Gets or sets the unique identifier for this mapping record.
        /// </summary>
        [Key]
        public int ID { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to FacultyMember.
        /// </summary>
        [Required]
        public Int32? FacultyMemberID { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to AcademicSubject.
        /// </summary>
        [Required]
        public Int32?  AcademicSubjectID { get; set; }

    }
}
