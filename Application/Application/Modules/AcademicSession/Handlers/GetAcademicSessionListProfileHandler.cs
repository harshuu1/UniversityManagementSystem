using MediatR;
using Interfaces;
using Application.Modules.AcademicSession.Queries;
using Entities.Models.Response;

namespace Application.Modules.AcademicSession.Handlers
{
    public class GetAcademicSessionListProfileHandler(IAcademicSession context) : IRequestHandler<GetAcademicSessionListProfileQuery, Response>
    {
        private readonly IAcademicSession _context = context;

        public async Task<Response> Handle(GetAcademicSessionListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetAcademicSession_AcademicSessionListProfile(request.Request);
            return result;
        }
    }
}
