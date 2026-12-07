using Entities.Models.Chart;
using System.ComponentModel.DataAnnotations;

namespace DTOs.Chart
{
    public class ChartDto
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
}
