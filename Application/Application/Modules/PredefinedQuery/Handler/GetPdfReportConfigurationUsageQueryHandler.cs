using Entities.Models.PredefinedQuery;
using Interfaces;
using MediatR;
using static Application.Modules.PredefinedQuery.Queries.PredefinedQueryQueries;

namespace Application.Modules.PredefinedQuery.Handler
{
    public class GetPdfReportConfigurationUsageQueryHandler
        : IRequestHandler<GetPdfReportConfigurationUsageQuery, PredefinedQueryUsageDtoModel>
    {
        private readonly IPredefinedQueryRepository _repository;

        public GetPdfReportConfigurationUsageQueryHandler(IPredefinedQueryRepository repository)
        {
            _repository = repository;
        }

        public async Task<PredefinedQueryUsageDtoModel> Handle(
            GetPdfReportConfigurationUsageQuery request,
            CancellationToken cancellationToken)
        {
            return await _repository.GetPredefinedQueryUsage(request.Id);
        }
    }
}
