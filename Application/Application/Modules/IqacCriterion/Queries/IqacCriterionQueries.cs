using DTOs.IqacCriterion;
using Entities.Models.IqacCriterion;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.IqacCriterion.Queries
{
     public sealed record GetAllIqacCriterionsQuery() : IRequest<IEnumerable<IqacCriterionModel>>;
     public sealed record GetIqacCriterionByIdQuery(Int32 Id) : IRequest<IqacCriterionModel?>;
     public sealed record GetIqacCriterionQuery(Request Request) : IRequest<Response>;
     public sealed record GetIqacCriterionListProfileQuery(Request Request) : IRequest<Response>;
}
