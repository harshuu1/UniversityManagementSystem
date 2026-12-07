using MediatR;
using Interfaces;
using Application.Modules.AcademicSubject.Queries;
using Entities.Models.Response;

namespace Application.Modules.AcademicSubject.Handlers
{
    public class GetAcademicSubjectHandler(IAcademicSubject context) : IRequestHandler<GetAcademicSubjectQuery, Response>
    {
        private readonly IAcademicSubject _context = context;

        public async Task<Response> Handle(GetAcademicSubjectQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetAcademicSubject(request.Request);
            return result;
        }
    }
}
