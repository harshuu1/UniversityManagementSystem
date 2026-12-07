using Entities.Models.ScholarshipScheme;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.ScholarshipScheme.CardView;

namespace Application.Modules.ScholarshipScheme.Commands
{
     public sealed record CreateScholarshipSchemeCommand(ScholarshipSchemeModel ScholarshipScheme) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateScholarshipSchemeCommand(ScholarshipSchemeModel ScholarshipScheme) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteScholarshipSchemeCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateScholarshipSchemeFormCommand(ScholarshipSchemeCardViewProfileDTO scholarshipscheme) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateScholarshipSchemeFormCommand(ScholarshipSchemeCardViewProfileDTO scholarshipscheme) : IRequest<CreationResponseModel<Int32>>;
}
