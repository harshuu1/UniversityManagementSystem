using System.ComponentModel.DataAnnotations;

namespace DTOs.Notification
{
    public class NotificationDto
    {
        /// <summary> The unique identifier of the notification. </summary>
        public int ID { get; set; }

        /// <summary> The message or body text of the notification. </summary>
        [Required(ErrorMessage = "Notification message is required")]
        public required string Notification { get; set; }

        /// <summary> A short, descriptive title for the notification. </summary>
        [Required(ErrorMessage = "Notification title is required")]
        public required string NotificationTitle { get; set; }

        /// <summary> The ID (string-based key or GUID) of the predefined query used for dynamic notifications. </summary>
        [Required(ErrorMessage = "Dynamic query is required")]
        public required string PredefinedQueryId { get; set; }

        /// <summary> The human-readable name of the associated predefined query. </summary>
        public string? QueryName { get; set; }

        /// <summary> The date when the notification starts or first becomes active. </summary>
        [Required(ErrorMessage = "Start date and time is required")]
        public DateTime StartDate { get; set; }

        /// <summary> The recurrence rule string (e.g., iCal RRULE) defining repeat schedules. </summary>
        public string? RecurrenceRule { get; set; }
        /// <summary> The ID of the form associated with the notification References the ClientForm table. </summary>
        public int? FormId { get; set; }
        /// <summary> The ID of the report associated with the notification References the Report table. </summary>
        public int? ReportId { get; set; }
        /// <summary> The display name of the associated report. </summary>
        public string? ReportName { get; set; }
        /// <summary> The display name of the form associated with the notification. </summary>
        public string? FormName { get; set; }
        /// <summary> The client form name when the notification is linked to a ClientForm. </summary>
        public string? ClientFormName { get; set; }
        /// <summary> The name of the table definition when the form is generated from a dynamic table. </summary>
        public string? TableDefinitionName { get; set; }
    }
}
