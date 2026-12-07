using Entities.Models.RecruiterCompany;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.RecruiterCompany.CardView;

namespace Application.Modules.RecruiterCompany.Commands
{
     public sealed record CreateRecruiterCompanyCommand(RecruiterCompanyModel RecruiterCompany) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateRecruiterCompanyCommand(RecruiterCompanyModel RecruiterCompany) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteRecruiterCompanyCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateRecruiterCompanyFormCommand(RecruiterCompanyCardViewProfileDTO recruitercompany) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateRecruiterCompanyFormCommand(RecruiterCompanyCardViewProfileDTO recruitercompany) : IRequest<CreationResponseModel<Int32>>;
}
