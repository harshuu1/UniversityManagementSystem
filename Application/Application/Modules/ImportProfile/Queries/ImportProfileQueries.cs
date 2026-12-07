using DTOs.ImportProfile;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.ImportProfile.Queries
{
    public class ImportProfileQueries
    {
        public sealed record GetsByTableIdQuery(int TableId) : IRequest<IEnumerable<ImportProfileDTO>>;
        public sealed record GetFieldsByTableIdQuery(int TableId) : IRequest<IEnumerable<FieldDefinitionDTO>>;
        public sealed record GetByIdQuery(int id) : IRequest<ImportProfileDTO>;
        public sealed record GetImporterQuery(Request Request, int id) : IRequest<Response>;
    }
}
