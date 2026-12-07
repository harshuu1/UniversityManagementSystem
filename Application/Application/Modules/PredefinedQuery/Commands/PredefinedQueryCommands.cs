using DTOs.PredefindQuery;
using Entities.Models.PredefinedQuery;
using MediatR;

namespace Application.Modules.PredefinedQuery.Commands
{
    public class PredefinedQueryCommands
    {
        // Create  PredefinedQuery
        public sealed record CreatePredefinedQueryCommand(PredefinedQueryDto Model) : IRequest<int>;

        // Update  PredefinedQuery
        public sealed record UpdateDynamicPredefinedQueryCommand(PredefinedQueryDto Model) : IRequest<bool>;

        // Delete  PredefinedQuery
        public sealed record DeletePredefinedQueryCommand(int Id) : IRequest<bool>;
    }
}
