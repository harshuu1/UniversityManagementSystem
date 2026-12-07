using Entities.Models.Table;
using Interfaces;
using MediatR;
using static Application.Modules.Table.Queries.TableQueries;

namespace Application.Modules.Table.Handlers;

public class GetAllTablesHandler(ITable _repository) : IRequestHandler<GetAllTablesQuery, IEnumerable<TableModel>>
{
    #region GETALL
    public async Task<IEnumerable<TableModel>> Handle(
        GetAllTablesQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.GetAll();
    }

    #endregion
}
