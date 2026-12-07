using DTOs.LmsCourseContent;
using Entities.Models.LmsCourseContent;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.LmsCourseContent.Queries
{
     public sealed record GetAllLmsCourseContentsQuery() : IRequest<IEnumerable<LmsCourseContentModel>>;
     public sealed record GetLmsCourseContentByIdQuery(Int32 Id) : IRequest<LmsCourseContentModel?>;
     public sealed record GetLmsCourseContentQuery(Request Request) : IRequest<Response>;
     public sealed record GetLmsCourseContentListProfileQuery(Request Request) : IRequest<Response>;
}
