using DTOs.Kpi;
using Entities.Models.Kpi;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.Kpi.Queries
{
    public class KpiQueries
    {
        // Get All Kpis
        public sealed record GetAllKpisQuery() : IRequest<List<KpiModel>>;
        // Get Kpi By Id
        public sealed record GetKpiByIdQuery(int Id) : IRequest<KpiDto?>;
        // Get All Kpi (Server Side Pagination) 
        public sealed record GetKpisQuery(Request Request) : IRequest<Response>;
        // Get Kpi usage By KpiId
        public sealed record GetKpiUsageQuery(int KpiId) : IRequest<KpiUsageDto>;
    }
}