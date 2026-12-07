using DTOs.FeeHead;
using Entities.Models.FeeHead;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.FeeHead.Queries
{
     public sealed record GetAllFeeHeadsQuery() : IRequest<IEnumerable<FeeHeadModel>>;
     public sealed record GetFeeHeadByIdQuery(Int32 Id) : IRequest<FeeHeadModel?>;
     public sealed record GetFeeHeadQuery(Request Request) : IRequest<Response>;
     public sealed record GetFeeHeadListProfileQuery(Request Request) : IRequest<Response>;
}
