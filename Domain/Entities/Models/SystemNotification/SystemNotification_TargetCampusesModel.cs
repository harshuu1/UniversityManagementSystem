using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models.SystemNotification
{
    /// <summary>
    /// Represents the mapping model for SystemNotification and TargetCampuses checkbox relationship.
    /// </summary>
    public class SystemNotification_TargetCampusesModel
    {
        /// <summary>
        /// Gets or sets the unique identifier for this mapping record.
        /// </summary>
        [Key]
        public int ID { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to SystemNotification.
        /// </summary>
        [Required]
        public Int32? SystemNotificationID { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to Campus.
        /// </summary>
        [Required]
        public Int32?  CampusID { get; set; }

    }
}
