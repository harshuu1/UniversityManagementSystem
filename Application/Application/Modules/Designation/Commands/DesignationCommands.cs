using Entities.Models.Designation;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.Designation.CardView;

namespace Application.Modules.Designation.Commands
{
     public sealed record CreateDesignationCommand(DesignationModel Designation) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateDesignationCommand(DesignationModel Designation) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteDesignationCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateDesignationFormCommand(DesignationCardViewProfileDTO designation) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateDesignationFormCommand(DesignationCardViewProfileDTO designation) : IRequest<CreationResponseModel<Int32>>;
}
