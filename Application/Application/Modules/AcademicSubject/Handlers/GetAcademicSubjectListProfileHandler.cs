using MediatR;
using Interfaces;
using Application.Modules.AcademicSubject.Queries;
using Entities.Models.Response;

namespace Application.Modules.AcademicSubject.Handlers
{
    public class GetAcademicSubjectListProfileHandler(IAcademicSubject context) : IRequestHandler<GetAcademicSubjectListProfileQuery, Response>
    {
        private readonly IAcademicSubject _context = context;

        public async Task<Response> Handle(GetAcademicSubjectListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetAcademicSubject_AcademicSubjectListProfile(request.Request);
            return result;
        }
    }
}
