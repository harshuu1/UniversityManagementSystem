using DTOs.DisciplinaryCase;
using Entities.Models.DisciplinaryCase;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.DisciplinaryCase.Queries
{
     public sealed record GetAllDisciplinaryCasesQuery() : IRequest<IEnumerable<DisciplinaryCaseModel>>;
     public sealed record GetDisciplinaryCaseByIdQuery(Int32 Id) : IRequest<DisciplinaryCaseModel?>;
     public sealed record GetDisciplinaryCaseQuery(Request Request) : IRequest<Response>;
     public sealed record GetDisciplinaryCaseListProfileQuery(Request Request) : IRequest<Response>;
}
