using System.ComponentModel.DataAnnotations;

namespace DTOs.DashboardProfiles
{
    public class DashboardProfileDTO
    {
        public int Id { get; set; }

        /// <summary> DashboardProfile name. </summary>
        [Required(ErrorMessage = "DashboardProfile name is required")]
        public required string Name { get; set; }

        /// <summary> DashboardProfile description. </summary>
        public string? Description { get; set; }

        /// <summary> Assigned chart configuration IDs. </summary>
        public List<int> ChartConfigurationId { get; set; } = new();// is just cleaner shorthand for = new List<int>();

        /// <summary> KPI IDs mapped to the profile via TileLayout. </summary>
        public List<int> KpiId { get; set; } = new();

        /// <summary> Notification IDs mapped to the profile via TileLayout. </summary>
        public List<int> NotificationId { get; set; } = new();

        /// <summary> Link IDs mapped to this dashboard profile. </summary>
        public List<int> LinkId { get; set; } = new();

        /// <summary> Assigned role IDs. </summary>
        public List<int> RoleId { get; set; } = new();

        /// <summary> Tile IDs included within the KPI Grid. </summary>
        public List<int>? KpiGridIds { get; set; }

        /// <summary> Tile IDs included within the Notification Grid. </summary>
        public List<int>? NotificationGridIds { get; set; }
    }

}
