using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.Chart
{
  public class GridChartConfigrationDto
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
        /// Display name used to label this chart configuration.
        /// </summary>
        [Required(ErrorMessage = "Display name is required.")]
        public required string DisplayName { get; set; }

        /// <summary>Name of the associated query.</summary>
        public string? QueryName { get; set; }

        /// <summary>Name of the associated chart.</summary>
        public string? ChartName { get; set; }

    }
}
