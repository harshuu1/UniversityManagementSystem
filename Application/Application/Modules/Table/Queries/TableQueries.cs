using Entities.Models.Table;
using MediatR;

namespace Application.Modules.Table.Queries;

public class TableQueries
{
    public sealed record GetAllTablesQuery() : IRequest<IEnumerable<TableModel>>;
    public sealed record GetAllFieldsOfTableQuery(string TableName) : IRequest<IEnumerable<string>>;
}
