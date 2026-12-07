namespace DTOs.Chart
{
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
