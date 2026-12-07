using MediatR;
using Interfaces;
using Application.Modules.AcademicProgram.Queries;
using Entities.Models.Response;

namespace Application.Modules.AcademicProgram.Handlers
{
    public class GetAcademicProgramHandler(IAcademicProgram context) : IRequestHandler<GetAcademicProgramQuery, Response>
    {
        private readonly IAcademicProgram _context = context;

        public async Task<Response> Handle(GetAcademicProgramQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetAcademicProgram(request.Request);
            return result;
        }
    }
}
