using Application.Modules.DynamicQuery.Queries;
using Entities.Models.DynamicQuery;
using Interfaces;
using MediatR;

namespace Application.Modules.DynamicQuery.Handler
{
    public class DynamicQueryHandler(IDynamicQuery dynamicQuery) : IRequestHandler<DynamicQueryQueries, QueryResponseModel>
    {
        private readonly IDynamicQuery _dynamicQuery = dynamicQuery;

        public async Task<QueryResponseModel> Handle(DynamicQueryQueries request, CancellationToken cancellationToken)
        {
            QueryResponseModel model = new();

            if (!string.IsNullOrEmpty(request.Request.Query))
            {
                model.Count = await _dynamicQuery.ExecuteQueryCountAsync(request.Request.Query);
            }
            else
            {
                model.Count = 0;
                model.Error = "query is invalid";
            }
            return model;
        }
    }
}