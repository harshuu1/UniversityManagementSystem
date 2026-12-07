using DTOs.Predefiend_Query_Parameter;
using Entities.Models.PredefinedQuery;
using MediatR;

namespace Application.Modules.PredefinedQuery.Commands
{
    public class PredefinedQueryParameterCommands
    {
        public sealed record BulkInsertOrUpdateParametersCommand(PredefinedModel PredefinedModel) : IRequest<bool>;

        // Create PredefinedQueryParameter
        public sealed record CreateParameterCommand(PredefinedQueryParameterDto Parameter) : IRequest<int>;

        // Update PredefinedQueryParameter
        public sealed record UpdateParameterCommand(PredefinedQueryParameterDto Parameter) : IRequest<bool>;

        // Delete PredefinedQueryParameter
        public sealed record DeleteParameterCommand(int Id) : IRequest<bool>;
    }
}
