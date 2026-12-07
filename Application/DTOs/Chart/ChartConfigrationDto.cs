using System.ComponentModel.DataAnnotations;

namespace DTOs.Chart
{
    public class ChartConfigrationDto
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
        public required string DisplayName { get; set; }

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
        /// <summary> End field for rangebar charts.</summary>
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
        public string? Name { get; set; }

        public class ChartConfigurationRequestDto
        {
            /// <summary>
            /// The main chart configuration payload.
            /// </summary>
            public ChartConfigrationDto? Configuration { get; set; }

            /// <summary>
            /// Fields selected by the user for chart mapping.
            /// </summary>
            public List<string>? SelectedFields { get; set; }
        }
    }
}
