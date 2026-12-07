using Entities.Models.College;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.College.CardView;

namespace Application.Modules.College.Commands
{
     public sealed record CreateCollegeCommand(CollegeModel College) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateCollegeCommand(CollegeModel College) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteCollegeCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateCollegeFormCommand(CollegeCardViewProfileDTO college) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateCollegeFormCommand(CollegeCardViewProfileDTO college) : IRequest<CreationResponseModel<Int32>>;
}
