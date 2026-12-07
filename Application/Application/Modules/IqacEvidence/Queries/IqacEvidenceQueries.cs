using Entities.Models.Department;
using DTOs.IqacEvidence;
using Entities.Models.IqacEvidence;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.IqacEvidence.Queries
{
     public sealed record GetAllIqacEvidencesQuery() : IRequest<IEnumerable<IqacEvidenceModel>>;
     public sealed record GetIqacEvidenceByIdQuery(Int32 Id) : IRequest<IqacEvidenceModel?>;
     public sealed record GetIqacEvidenceQuery(Request Request) : IRequest<Response>;
     public sealed record GetDepartmentByPlantIdQuery(Int32 Id) : IRequest<IEnumerable<DepartmentModel>>;
     public sealed record GetIqacEvidenceListProfileQuery(Request Request) : IRequest<Response>;
}
