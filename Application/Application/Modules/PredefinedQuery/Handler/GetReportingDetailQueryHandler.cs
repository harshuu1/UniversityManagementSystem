using DTOs.PredefindQuery;
using Interfaces;
using MediatR;
using static Application.Modules.PredefinedQuery.Queries.PredefinedQueryQueries;

namespace Application.Modules.PredefinedQuery.Handler;

public class GetReportingDetailQueryOptionsHandler(IPredefinedQueryRepository _repository) : IRequestHandler<GetReportingDetailQueryQuery, List<DetailQueryDto>>
{
    public async Task<List<DetailQueryDto>> Handle( GetReportingDetailQueryQuery request, CancellationToken cancellationToken)
    {
        var currentQueryId = request.CurrentQueryId;


        var detailQueries = await _repository.GetReportDetailQuery(currentQueryId);

        return detailQueries
            .OrderBy(x => x.Name)
            .ToList();
    }
}

