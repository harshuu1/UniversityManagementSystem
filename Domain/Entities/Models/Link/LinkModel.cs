namespace Entities.Models.Link
{
    public class LinkModel : CommonFields
    {
        /// <summary> The unique identifier of the link. </summary>
        public int ID { get; set; }

        /// <summary> The display name or title of the link. </summary>
        public string? Name { get; set; }

        /// <summary> The target URL or route path this link navigates to. </summary>
        public string? Url { get; set; }

        /// <summary> The tooltip text displayed when hovering over the link. </summary>
        public string? ToolTip { get; set; }

        /// <summary> The unique identifier of the parent dashboard link (for grouping or hierarchy). </summary>
        public int DashboardLinkId { get; set; }

        /// <summary> The associated dashboard profile identifier this link belongs to. </summary>
        public int DashboardProfileId { get; set; }
    }
}
