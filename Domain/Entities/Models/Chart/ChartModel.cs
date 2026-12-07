using System.ComponentModel.DataAnnotations;

namespace Entities.Models.Chart
{
    /// <summary>
    /// Represents a chart with its basic details and a list of configurations.
    /// </summary>
    public class ChartModel
    {
        /// <summary>
        /// Unique identifier for the chart.
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// Name of the chart.
        /// </summary>
        [Required(ErrorMessage = "Chart name is required.")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Chart type (e.g., bar, line, pie).
        /// </summary>
        [Required(ErrorMessage = "Chart type is required.")]
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// Collection of configurations associated with the chart.
        /// </summary>
        public List<ChartConfiguration> Configurations { get; set; } = new();
    }

    /// <summary>
    /// Represents an individual configuration for a chart with data bindings and options.
    /// </summary>
    public class ChartConfiguration : CommonFields
    {
        /// <summary>
        /// Unique identifier for the chart configuration.
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// Foreign key referencing the associated chart.
        /// </summary>
        [Required]
        public int ChartId { get; set; }

        /// <summary>
        /// Foreign key referencing the query used to fetch chart data.
        /// </summary>
        [Required]
        public int QueryId { get; set; }

        /// <summary>
        /// Optional description for the configuration.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Display name used to label this chart configuration.
        /// </summary>
        [Required(ErrorMessage = "Display name is required.")]
        public string? DisplayName { get; set; }

        /// <summary>Field name used as the X-axis value.</summary>
        public string? XField { get; set; }

        /// <summary>Field name used as the Y-axis value.</summary>
        public string? YField { get; set; }

        /// <summary>Field used to group or categorize series.</summary>
        public string? SeriesField { get; set; }

        /// <summary>Field used for bubble size or marker size.</summary>
        public string? SizeField { get; set; }

        /// <summary>Low value field (used in OHLC/Candlestick charts).</summary>
        public string? LowField { get; set; }

        /// <summary>High value field (used in OHLC/Candlestick charts).</summary>
        public string? HighField { get; set; }

        /// <summary>Opening value (used in OHLC charts).</summary>
        public string? OpenField { get; set; }

        /// <summary>Closing value (used in OHLC charts).</summary>
        public string? CloseField { get; set; }

        /// <summary>Volume field (used in financial charts).</summary>
        public string? VolumeField { get; set; }

        /// <summary>Category field for categorical charts.</summary>
        public string? CategoryField { get; set; }

        /// <summary>Value field for single-value charts.</summary>
        public string? ValueField { get; set; }

        /// <summary> Start field for rangebar charts.</summary>
        public string? FromField { get; set; }
        /// <summary> End  field for rangebar charts.</summary>
        public string? ToField { get; set; }
        /// <summary>
        /// Serialized JSON string storing chart-specific options.
        /// </summary>
        public string? ChartOptionsJson { get; set; }

        /// <summary>Title displayed on the X-axis.</summary>
        public string? XAxisTitle { get; set; }

        /// <summary>Title displayed on the Y-axis.</summary>
        public string? YAxisTitle { get; set; }

        /// <summary>
        /// Indicates whether to show a legend on the chart.
        /// </summary>
        public bool ShowLegend { get; set; } = true;

        /// <summary>
        /// Determines whether series should be displayed in stacked mode.
        /// </summary>
        public bool IsStacked { get; set; } = false;

        /// <summary>Name of the associated query.</summary>
        public string? QueryName { get; set; }

        /// <summary>Name of the associated chart.</summary>
        public string? ChartName { get; set; }

        /// <summary>
        /// List of selected fields used for chart binding or configuration.
        /// </summary>
        public List<string>? SelectedFields { get; set; }

        /// <summary>
        /// Request object for submitting chart configuration along with selected fields.
        /// </summary>
        public class ChartConfigurationRequest
        {
            /// <summary>
            /// The main chart configuration payload.
            /// </summary>
            public ChartConfiguration? Configuration { get; set; }

            /// <summary>
            /// Fields selected by the user for chart mapping.
            /// </summary>
            public List<string>? SelectedFields { get; set; }
        }
    }
}
