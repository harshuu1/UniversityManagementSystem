using Entities.Models.PredefinedQuery;
using Interfaces;
using MediatR;
using static Application.Modules.PredefinedQuery.Queries.PredefinedQueryParameterQueries;

namespace Application.Modules.PredefinedQuery.Handler
{
    public class GetAllParametersHandler(IPredefinedQueryParameter repository) : IRequestHandler<GetAllParametersQuery, IEnumerable<PredefinedQueryParameterModel>>
    {
        private readonly IPredefinedQueryParameter _repository = repository;

        public async Task<IEnumerable<PredefinedQueryParameterModel>> Handle(GetAllParametersQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetAll();
        }
    }
}
