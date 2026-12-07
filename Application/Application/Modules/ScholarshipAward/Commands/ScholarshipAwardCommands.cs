using Entities.Models.ScholarshipAward;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.ScholarshipAward.CardView;

namespace Application.Modules.ScholarshipAward.Commands
{
     public sealed record CreateScholarshipAwardCommand(ScholarshipAwardModel ScholarshipAward) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateScholarshipAwardCommand(ScholarshipAwardModel ScholarshipAward) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteScholarshipAwardCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateScholarshipAwardFormCommand(ScholarshipAwardCardViewProfileDTO scholarshipaward) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateScholarshipAwardFormCommand(ScholarshipAwardCardViewProfileDTO scholarshipaward) : IRequest<CreationResponseModel<Int32>>;
}
