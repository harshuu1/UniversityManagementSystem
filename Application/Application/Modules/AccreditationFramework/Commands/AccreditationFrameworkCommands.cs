using Entities.Models.AccreditationFramework;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.AccreditationFramework.CardView;

namespace Application.Modules.AccreditationFramework.Commands
{
     public sealed record CreateAccreditationFrameworkCommand(AccreditationFrameworkModel AccreditationFramework) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateAccreditationFrameworkCommand(AccreditationFrameworkModel AccreditationFramework) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteAccreditationFrameworkCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateAccreditationFrameworkFormCommand(AccreditationFrameworkCardViewProfileDTO accreditationframework) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateAccreditationFrameworkFormCommand(AccreditationFrameworkCardViewProfileDTO accreditationframework) : IRequest<CreationResponseModel<Int32>>;
}
