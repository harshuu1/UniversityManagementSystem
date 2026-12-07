using System.Text.Json.Serialization;

namespace Entities.Models.Kpi
{
    public class KpiModel : CommonFields
    {
        /// <summary>The unique id of the Kpi.</summary>
        public int ID { get; set; }

        /// <summary>The KPITitle of the Kpi.</summary>
        public string? KPITitle { get; set; }

        /// <summary>The DisplayName of the Kpi.</summary>
        public string? DisplayName { get; set; }

        /// <summary>Target value that the KPI aims to achieve.</summary>
        public int GoalValue { get; set; }

        /// <summary>Current/actual calculated value of the KPI.</summary>
        public int? ActualValue { get; set; }

        /// <summary>Threshold value for determining KPI status.</summary>
        public int Threshold { get; set; }

        /// <summary>SQL query associated with the KPI.</summary>
        public string? KPIQuery { get; set; }

        /// <summary>ID of predefined query.</summary>
        public int PredefinedQueryId { get; set; }

        /// <summary>Internal KPI status (numeric form).</summary>
        public int? Status { get; set; }

        /// <summary>Processed status code returned to UI.</summary>
        [JsonPropertyName("kpiStatus")]
        public int? KpiStatus { get; set; }


        /// <summary>Icon to represent KPI state visually.</summary>
        [JsonPropertyName("kpiStatusIcon")]
        public string? KpiStatusIcon { get; set; }

        /// <summary>Result count for KPI query.</summary>
        public int QueryCount { get; set; }

        /// <summary>Indicates if an operation (query execution) succeeded.</summary>
        public bool Success { get; set; }

        /// <summary>Additional details or error messages.</summary>
        public string? Message { get; set; }

        // ── Linked Report ───────────────────────────────────────

        /// <summary>
        /// ID of the report linked to the KPI.
        /// </summary>
        public int? LinkedReportId { get; set; }

        // ── Linked Form ─────────────────────────────────────────

        /// <summary>
        /// ID of the form linked to the KPI.
        /// </summary>
        public int? LinkedFormId { get; set; }
    }
}
