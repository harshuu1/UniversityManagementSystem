using Entities.Models.Table;
using Interfaces;
using MediatR;
using static Application.Modules.TableDefination.Queries.TableDefinationQueries;

namespace Application.Modules.TableDefination.Handler
{
    public class GetTablesHandler(ITable repository) :IRequestHandler<GetTablesQuery, List<TableModel>>
    {
        private readonly ITable _repository = repository;

        public async Task<List<TableModel>> Handle(GetTablesQuery request, CancellationToken cancellationToken)
        {
            var response = await _repository.GetTables();
            return response;
        }
    }
}
