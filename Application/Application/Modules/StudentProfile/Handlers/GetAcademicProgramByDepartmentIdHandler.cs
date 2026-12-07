using MediatR;
using Interfaces;
using Entities.Models.AcademicProgram;
using Application.Modules.StudentProfile.Queries;

namespace Application.Modules.StudentProfile.Handlers
{
    public class GetAcademicProgramByDepartmentIdHandler(IStudentProfile context) : IRequestHandler<GetAcademicProgramByDepartmentIdQuery, IEnumerable<AcademicProgramModel>>
    {
        private readonly IStudentProfile _context = context;

        public async Task<IEnumerable<AcademicProgramModel>> Handle(GetAcademicProgramByDepartmentIdQuery request, CancellationToken cancellationToken)
        {
            var response = await _context.GetAcademicProgramByDepartmentId(request.Id);

            if (response == null)
            {
                throw new KeyNotFoundException($"{nameof(response)} not found.");
            }

            return response;
        }
    }
}
