using Entities.Models.AcademicProgram;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.AcademicProgram.CardView;

namespace Application.Modules.AcademicProgram.Commands
{
     public sealed record CreateAcademicProgramCommand(AcademicProgramModel AcademicProgram) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateAcademicProgramCommand(AcademicProgramModel AcademicProgram) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteAcademicProgramCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateAcademicProgramFormCommand(AcademicProgramCardViewProfileDTO academicprogram) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateAcademicProgramFormCommand(AcademicProgramCardViewProfileDTO academicprogram) : IRequest<CreationResponseModel<Int32>>;
}
