using DTOs.ScopeFields;
using Entities.Models.ScopeFields;
using Entities.Models.Table;
using MediatR;

namespace Application.Modules.ScopeField.Queries
{
    public class ScopeFieldQueries
    {
        public sealed record GetScopedTableDataQuery(int TableID) : IRequest<ScopeFieldsModel>;

        public sealed record GetScopeTablesQuery() : IRequest<List<TableModel>>;

        public sealed record GetSaveScopeFieldDataQuery(int userId) : IRequest<List<ScopeFieldSaveDTO>>;

    }
}
