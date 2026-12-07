using System.ComponentModel.DataAnnotations;

namespace DTOs.Kpi
{
    public class KpiDto
    {
        /// <summary>The unique id of the Kpi.</summary>
        public int? Id { get; set; }

        /// <summary>KPI title.</summary>
        [Required(ErrorMessage = "KPITitle is required")]
        public string KPITitle { get; set; }=string.Empty;

        /// <summary>Display name for UI.</summary>
        [Required(ErrorMessage = "DisplayName is required")]
        public string DisplayName { get; set; } = string.Empty;

        //[Required(ErrorMessage = "Dynamic Query is required")]
        public string? kpiQuery { get; set; }

        /// <summary>Target value.</summary>
        [Required(ErrorMessage = "GoalValue is required")]
        public int GoalValue { get; set; }

        /// <summary>Actual KPI value.</summary>
        public int? ActualValue { get; set; }

        /// <summary>Threshold for KPI.</summary>
        [Required(ErrorMessage = "Threshold is required")]
        public int Threshold { get; set; }

        /// <summary>Selected predefined query ID.</summary>
        [Required(ErrorMessage = "PredefinedQueryId is required")]
        public int PredefinedQueryId { get; set; }

        // ── Linked Report ────────────────────────────────────────

        /// <summary>
        /// ID of the report linked to the KPI.
        /// </summary>
        public int? LinkedReportId { get; set; }

        /// <summary>
        /// Name of the linked report displayed as a hyperlink.
        /// </summary>
        public string? LinkedReportName { get; set; }

        // ── Linked Form ──────────────────────────────────────────

        /// <summary>
        /// ID of the form linked to the KPI.
        /// </summary>
        public int? LinkedFormId { get; set; }

        /// <summary>
        /// Name of the linked form displayed as a hyperlink.
        /// </summary>
        public string? LinkedFormName { get; set; }

        /// <summary>
        /// Database table name of the linked form.
        /// </summary>
        public string? LinkedFormTableName { get; set; }

    }
}