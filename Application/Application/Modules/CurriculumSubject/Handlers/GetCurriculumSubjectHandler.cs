using MediatR;
using Interfaces;
using Application.Modules.CurriculumSubject.Queries;
using Entities.Models.Response;

namespace Application.Modules.CurriculumSubject.Handlers
{
    public class GetCurriculumSubjectHandler(ICurriculumSubject context) : IRequestHandler<GetCurriculumSubjectQuery, Response>
    {
        private readonly ICurriculumSubject _context = context;

        public async Task<Response> Handle(GetCurriculumSubjectQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetCurriculumSubject(request.Request);
            return result;
        }
    }
}
