using DTOs.Chart;
using Entities.Models.Chart;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.Chart.Queries
{
    public class ChartQueries
    {
        // Get All Charts
        public sealed record GetAllChartsQuery : IRequest<IEnumerable<ChartModel>>;
        // Get Chart Configuration By Id.
        public sealed record GetChartConfigurationByIdQuery(int Id) : IRequest<ChartConfigrationDto?>;
        // Fetches available fields from a stored query using the Query Id
        public sealed record GetFieldsFromQuery(int QueryId) : IRequest<List<Dictionary<string, object>>>;
        // Get Chart Dependency For Deletion
        public sealed record GetChartUsageQuery(int ChartConfigurationId) : IRequest<List<Dictionary<string, object>>>;
        // Get All Chart Configuration (Server Side Pagination)
        public sealed record GetChartConfigurationsQuery(Request PagingRequest) : IRequest<Response>;
        // Generate Chart
        public sealed record GenerateChartQuery(int ConfigId) : IRequest<object>;
    }
}