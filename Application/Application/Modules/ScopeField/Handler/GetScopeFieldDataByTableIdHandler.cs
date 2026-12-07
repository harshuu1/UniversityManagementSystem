using Entities.Models.ScopeFields;
using Interfaces;
using MediatR;
using static Application.Modules.ScopeField.Queries.ScopeFieldQueries;

namespace Application.Modules.ScopeField.Handler
{
    public class GetScopedTableDataHandler(IScopeField repository) : IRequestHandler<GetScopedTableDataQuery, ScopeFieldsModel>
    {
        private readonly IScopeField _repository = repository;

        public async Task<ScopeFieldsModel> Handle(GetScopedTableDataQuery request,
            CancellationToken cancellationToken)
        {
            return await _repository.GetScopedTableData(request.TableID);
        }
    }
}