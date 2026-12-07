using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.Kpi
{
    public class GridKpiDto
    {
        /// <summary>The unique id of the Kpi.</summary>
        public int? Id { get; set; }

        /// <summary>KPI title.</summary>
        [Required(ErrorMessage = "KPITitle is required")]
        public string KPITitle { get; set; } = string.Empty;

        /// <summary>Display name for UI.</summary>
        [Required(ErrorMessage = "DisplayName is required")]
        public string DisplayName { get; set; } = string.Empty;

        //[Required(ErrorMessage = "Dynamic Query is required")]
        public string? kpiQuery { get; set; }

        /// <summary>Target value.</summary>
        [Required(ErrorMessage = "GoalValue is required")]
        public int GoalValue { get; set; }

        /// <summary>Threshold for KPI.</summary>
        [Required(ErrorMessage = "Threshold is required")]
        public int Threshold { get; set; }

        /// <summary>
        /// ID of the report linked to the KPI.
        /// </summary>
        public int? LinkedReportId { get; set; }

        /// <summary>
        /// Name of the linked report displayed as a hyperlink.
        /// </summary>
        public string? LinkedReportName { get; set; }

        /// <summary>
        /// Direct URL of the linked report if stored in the database.
        /// </summary>
        public string? LinkedReportUrl { get; set; }

        /// <summary>
        /// ID of the form linked to the KPI.
        /// </summary>
        public int? LinkedFormId { get; set; }

        /// <summary>
        /// Name of the linked form displayed as a hyperlink.
        /// </summary>
        public string? LinkedFormName { get; set; }

        /// <summary>
        /// Status code indicating the current state of the KPI.
        /// </summary>
        public int? KpiStatus { get; set; }

        /// <summary>
        /// Database table name associated with the linked form.
        /// </summary>
        public string? LinkedFormTableName { get; set; }

    }
}