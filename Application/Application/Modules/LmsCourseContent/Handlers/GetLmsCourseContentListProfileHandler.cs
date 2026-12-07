using MediatR;
using Interfaces;
using Application.Modules.LmsCourseContent.Queries;
using Entities.Models.Response;

namespace Application.Modules.LmsCourseContent.Handlers
{
    public class GetLmsCourseContentListProfileHandler(ILmsCourseContent context) : IRequestHandler<GetLmsCourseContentListProfileQuery, Response>
    {
        private readonly ILmsCourseContent _context = context;

        public async Task<Response> Handle(GetLmsCourseContentListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetLmsCourseContent_LmsCourseContentListProfile(request.Request);
            return result;
        }
    }
}
