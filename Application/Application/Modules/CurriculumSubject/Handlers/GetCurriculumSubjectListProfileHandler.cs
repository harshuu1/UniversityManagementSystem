using MediatR;
using Interfaces;
using Application.Modules.CurriculumSubject.Queries;
using Entities.Models.Response;

namespace Application.Modules.CurriculumSubject.Handlers
{
    public class GetCurriculumSubjectListProfileHandler(ICurriculumSubject context) : IRequestHandler<GetCurriculumSubjectListProfileQuery, Response>
    {
        private readonly ICurriculumSubject _context = context;

        public async Task<Response> Handle(GetCurriculumSubjectListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetCurriculumSubject_CurriculumSubjectListProfile(request.Request);
            return result;
        }
    }
}
