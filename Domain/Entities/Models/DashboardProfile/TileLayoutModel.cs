using Entities.Models.Link;

namespace Entities.Models.DashboardProfile
{
    public class TileLayoutModel : CommonFields
    {
        /// <summary> Dashboard profile this tile belongs to. </summary>
        public int DashboardProfileId { get; set; }

        /// <summary> Chart configuration mapped to this tile. </summary>
        public int? ChartConfigurationId { get; set; }

        /// <summary> Notification mapped to this tile. </summary>
        public int? NotificationId { get; set; }

        /// <summary> KPI mapped to this tile. </summary>
        public int? KpiId { get; set; }

        /// <summary> Tile starting row position. </summary>
        public int Row { get; set; }

        /// <summary> Tile starting column position. </summary>
        public int Col { get; set; }

        /// <summary> Number of rows the tile covers. </summary>
        public int RowSpan { get; set; }

        /// <summary> Number of columns the tile covers. </summary>
        public int ColSpan { get; set; }

        /// <summary> Display order of the tile. </summary>
        public int DisplayOrder { get; set; }

        /// <summary> Tile ID. </summary>
        public int Id { get; set; }

        /// <summary> User ID for personalized layouts (optional). </summary>
        public int? UserId { get; set; }

        /// <summary> Role ID for role-based dashboards. </summary>
        public int RoleId { get; set; }


        /// <summary> Indicates if this tile belongs to Notification Grid. </summary>
        public bool IsNotificationGrid { get; set; }

        /// <summary> Indicates if this tile belongs to KPI Grid. </summary>
        public bool IsKpiGrid { get; set; }

        /// <summary> Notification name (readable title). </summary>
        public string? NotificationName { get; set; }

        /// <summary> KPI name (readable title). </summary>
        public string? KpiName { get; set; }

        /// <summary> Query result count for KPI/Notification. </summary>
        public int? QueryCount { get; set; }

        /// <summary> KPI query text. </summary>
        public string? KPIQuery { get; set; }

        /// <summary> Computed KPI value displayed on the tile. </summary>
        public string? KpiCount { get; set; }

        /// <summary> Dynamic SQL query mapped to tile. </summary>
        public string? DynamicQuery { get; set; }

        /// <summary> Chart name. </summary>
        public string? ChartName { get; set; }

        /// <summary> Chart display name. </summary>
        public string? DisplayName { get; set; }

        /// <summary> Notification title. </summary>
        public string? NotificationTitle { get; set; }

        /// <summary> KPI status indicator. </summary>
        public int? KpiStatus { get; set; }

        /// <summary> KPI goal value. </summary>
        public int? GoalValue { get; set; }

        /// <summary> KPI threshold value. </summary>
        public int? Threshold { get; set; }

        /// <summary> Icon name used for KPI or Notification tile. </summary>
        public string? IconName { get; set; }

        /// <summary> Original tile ID (used when cloning layouts). </summary>
        public int? OriginalTileId { get; set; }

        /// <summary> Link mapped to this tile. </summary>
        public int? LinkId { get; set; }

        /// <summary> Link display name. </summary>
        public string? LinkName { get; set; }

        /// <summary> URL of the link. </summary>
        public string? LinkUrl { get; set; }

        /// <summary> Tooltip text for the link. </summary>
        public string? LinkToolTip { get; set; }

        /// <summary> List of link records associated with this tile (used only in combined fetch queries). </summary>
        public List<LinkModel>? Links { get; set; }

        /// <summary> Saved KPI grid tile IDs (comma-separated). </summary>
        public string? GridKpiIds { get; set; }

        /// <summary> Saved Notification grid tile IDs (comma-separated). </summary>
        public string? GridNotificationIds { get; set; }
    }
}
