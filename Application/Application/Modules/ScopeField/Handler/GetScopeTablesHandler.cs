using Entities.Models.Table;
using Interfaces;
using MediatR;
using static Application.Modules.ScopeField.Queries.ScopeFieldQueries;

namespace Application.Modules.ScopeField.Handler
{
    public class GetScopeTablesHandler(IScopeField repository) : IRequestHandler<GetScopeTablesQuery, List<TableModel>>
    {
        private readonly IScopeField _repository = repository;

        public async Task<List<TableModel>> Handle(GetScopeTablesQuery request, CancellationToken cancellationToken)
        {
            var response = await _repository.GetTableswithIsLookup();
            return response;
        }
    }
}