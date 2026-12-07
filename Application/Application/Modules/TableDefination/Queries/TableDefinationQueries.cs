using Entities.Models.Table;
using MediatR;

namespace Application.Modules.TableDefination.Queries
{
    public class TableDefinationQueries
    {
        public sealed record GetTablesQuery() : IRequest<List<TableModel>>;
        public sealed record GetFieldsOfTableByNameQuery(string tableName) : IRequest<List<string>>;
    }
}
