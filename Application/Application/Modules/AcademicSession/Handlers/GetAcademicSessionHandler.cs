using MediatR;
using Interfaces;
using Application.Modules.AcademicSession.Queries;
using Entities.Models.Response;

namespace Application.Modules.AcademicSession.Handlers
{
    public class GetAcademicSessionHandler(IAcademicSession context) : IRequestHandler<GetAcademicSessionQuery, Response>
    {
        private readonly IAcademicSession _context = context;

        public async Task<Response> Handle(GetAcademicSessionQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetAcademicSession(request.Request);
            return result;
        }
    }
}
