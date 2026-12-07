namespace Entities.Models.DashboardProfile
{
    public class DashboardProfileModel : CommonFields
    {
        /// <summary> Dashboard Profile ID. </summary>
        public int Id { get; set; }

        /// <summary> DashboardProfile name. </summary>
        public string? Name { get; set; }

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
        public class DashboardUsage
        {
            /// <summary> Usage name. </summary>
            public string? Name { get; set; }

            /// <summary> Usage type. </summary>
            public string? Type { get; set; }
        }
}
