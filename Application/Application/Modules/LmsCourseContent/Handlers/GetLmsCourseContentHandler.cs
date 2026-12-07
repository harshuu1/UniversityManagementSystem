using MediatR;
using Interfaces;
using Application.Modules.LmsCourseContent.Queries;
using Entities.Models.Response;

namespace Application.Modules.LmsCourseContent.Handlers
{
    public class GetLmsCourseContentHandler(ILmsCourseContent context) : IRequestHandler<GetLmsCourseContentQuery, Response>
    {
        private readonly ILmsCourseContent _context = context;

        public async Task<Response> Handle(GetLmsCourseContentQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetLmsCourseContent(request.Request);
            return result;
        }
    }
}
