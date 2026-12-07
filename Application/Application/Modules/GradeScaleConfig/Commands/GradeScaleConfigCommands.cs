using Entities.Models.GradeScaleConfig;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.GradeScaleConfig.CardView;

namespace Application.Modules.GradeScaleConfig.Commands
{
     public sealed record CreateGradeScaleConfigCommand(GradeScaleConfigModel GradeScaleConfig) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateGradeScaleConfigCommand(GradeScaleConfigModel GradeScaleConfig) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteGradeScaleConfigCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateGradeScaleConfigFormCommand(GradeScaleConfigCardViewProfileDTO gradescaleconfig) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateGradeScaleConfigFormCommand(GradeScaleConfigCardViewProfileDTO gradescaleconfig) : IRequest<CreationResponseModel<Int32>>;
}
