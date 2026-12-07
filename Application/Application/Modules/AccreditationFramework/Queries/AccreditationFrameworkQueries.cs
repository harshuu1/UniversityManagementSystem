using DTOs.AccreditationFramework;
using Entities.Models.AccreditationFramework;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.AccreditationFramework.Queries
{
     public sealed record GetAllAccreditationFrameworksQuery() : IRequest<IEnumerable<AccreditationFrameworkModel>>;
     public sealed record GetAccreditationFrameworkByIdQuery(Int32 Id) : IRequest<AccreditationFrameworkModel?>;
     public sealed record GetAccreditationFrameworkQuery(Request Request) : IRequest<Response>;
     public sealed record GetAccreditationFrameworkListProfileQuery(Request Request) : IRequest<Response>;
}
