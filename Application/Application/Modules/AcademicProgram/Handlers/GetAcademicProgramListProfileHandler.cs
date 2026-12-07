using MediatR;
using Interfaces;
using Application.Modules.AcademicProgram.Queries;
using Entities.Models.Response;

namespace Application.Modules.AcademicProgram.Handlers
{
    public class GetAcademicProgramListProfileHandler(IAcademicProgram context) : IRequestHandler<GetAcademicProgramListProfileQuery, Response>
    {
        private readonly IAcademicProgram _context = context;

        public async Task<Response> Handle(GetAcademicProgramListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetAcademicProgram_AcademicProgramListProfile(request.Request);
            return result;
        }
    }
}
