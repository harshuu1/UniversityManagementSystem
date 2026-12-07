using MediatR;
using Interfaces;
using Application.Modules.Curriculum.Queries;
using Entities.Models.Response;

namespace Application.Modules.Curriculum.Handlers
{
    public class GetCurriculumListProfileHandler(ICurriculum context) : IRequestHandler<GetCurriculumListProfileQuery, Response>
    {
        private readonly ICurriculum _context = context;

        public async Task<Response> Handle(GetCurriculumListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetCurriculum_CurriculumListProfile(request.Request);
            return result;
        }
    }
}
