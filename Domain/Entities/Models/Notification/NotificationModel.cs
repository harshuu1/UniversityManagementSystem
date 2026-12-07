namespace Entities.Models.Notification
{
    public class NotificationModel : CommonFields
    {
        /// <summary> The unique identifier of the notification. </summary>
        public int ID { get; set; }

        /// <summary> The message or body text of the notification. </summary>
        public string? Notification { get; set; }

        /// <summary> A short, descriptive title for the notification. </summary>
        public string? NotificationTitle { get; set; }

        /// <summary> The ID (string-based key or GUID) of the predefined query used for dynamic notifications. </summary>
        public string? PredefinedQueryId { get; set; }

        /// <summary> The human-readable name of the associated predefined query. </summary>
        public string? QueryName { get; set; }

        /// <summary> The date when the notification starts or first becomes active. </summary>
        public DateTime StartDate { get; set; }

        /// <summary> The recurrence rule string (e.g., iCal RRULE) defining repeat schedules. </summary>
        public string? RecurrenceRule { get; set; }

        /// <summary> The total number of records or items matching the linked query. </summary>
        public int? QueryCount { get; set; }

        /// <summary> The ID of the form associated with the notification References the ClientForm table. </summary>
        public int? FormId { get; set; }
        /// <summary> The ID of the report associated with the notification References the Report table. </summary>
        public int? ReportId { get; set; }
        /// <summary> The display name of the associated report. </summary>
        public string? ReportName { get; set; }
        /// <summary> The display name of the form associated with the notification. </summary>
        public string? FormName { get; set; }
    }

    public class NotificationUsageModel
    {
        //public int Id { get; set; }
        public string? DashboardProfileName { get; set; }
        //public int NotificationId { get; set; }
    }
}
