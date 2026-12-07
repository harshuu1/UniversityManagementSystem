using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models.PlacementDrive
{
    /// <summary>
    /// Represents the mapping model for PlacementDrive and EligiblePrograms checkbox relationship.
    /// </summary>
    public class PlacementDrive_EligibleProgramsModel
    {
        /// <summary>
        /// Gets or sets the unique identifier for this mapping record.
        /// </summary>
        [Key]
        public int ID { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to PlacementDrive.
        /// </summary>
        [Required]
        public Int32? PlacementDriveID { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to AcademicProgram.
        /// </summary>
        [Required]
        public Int32?  AcademicProgramID { get; set; }

    }
}
