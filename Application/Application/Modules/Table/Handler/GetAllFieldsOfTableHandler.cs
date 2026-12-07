using Interfaces;
using MediatR;
using static Application.Modules.Table.Queries.TableQueries;

namespace Application.Modules.Table.Handler;

public class GetAllFieldsOfTableHandler(ITable _repository)
        : IRequestHandler<GetAllFieldsOfTableQuery, IEnumerable<string>>
{
    #region GetAllFieldByTableName

    public async Task<IEnumerable<string>> Handle(
        GetAllFieldsOfTableQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.GetAllFieldsList(request.TableName);
    }

    #endregion
}
