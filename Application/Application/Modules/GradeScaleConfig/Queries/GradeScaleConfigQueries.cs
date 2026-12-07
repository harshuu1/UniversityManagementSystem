using DTOs.GradeScaleConfig;
using Entities.Models.GradeScaleConfig;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.GradeScaleConfig.Queries
{
     public sealed record GetAllGradeScaleConfigsQuery() : IRequest<IEnumerable<GradeScaleConfigModel>>;
     public sealed record GetGradeScaleConfigByIdQuery(Int32 Id) : IRequest<GradeScaleConfigModel?>;
     public sealed record GetGradeScaleConfigQuery(Request Request) : IRequest<Response>;
     public sealed record GetGradeScaleConfigListProfileQuery(Request Request) : IRequest<Response>;
}
