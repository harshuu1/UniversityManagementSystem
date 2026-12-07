using DTOs.FieldDefination;
using MediatR;

namespace Application.Modules.FieldDefinition.Queries
{
    public class FieldDefinitionQueries
    {
        //Get Fields By Table
        public sealed record GetFieldsByTableQuery(int TableId) : IRequest<IEnumerable<FieldDefinitionDto>>;
    }
}