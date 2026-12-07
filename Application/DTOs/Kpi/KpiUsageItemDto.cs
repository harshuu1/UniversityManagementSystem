
namespace DTOs.Kpi
{
    public class KpiUsageItemDto
    { /// <summary>The unique id of the Kpi.</summary>
        public int? UsageId { get; set; }
        /// <summary>Name of the Dashboard Profile.</summary>
        public string? DashboardProfileName { get; set; }
        /// <summary>Id of the KPI used.</summary>
        public int KpiId { get; set; }
        /// <summary>DashboardProfileId from DashboardKpi.</summary>
        public int? DashboardProfileId { get; set; }
        /// <summary>Id from DashboardKpiGrid (if KPI is used inside grid).</summary>
        public int? DashboardKpiGridId { get; set; }
        /// <summary>DashboardProfileId from DashboardKpiGrid (grid usage).</summary>
        public int? GridProfileId { get; set; }
    }
    public class KpiUsageDto
    {   /// <summary>The unique id of the Kpi.</summary>
        public int KpiId { get; set; }
        /// <summary>Detailed usage information (e.g., where KPI is used).</summary>
        public List<KpiUsageItemDto>? UsageList { get; set; }
    }
}
