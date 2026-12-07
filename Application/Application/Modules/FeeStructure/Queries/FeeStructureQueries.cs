using DTOs.FeeStructure;
using Entities.Models.FeeStructure;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.FeeStructure.Queries
{
     public sealed record GetAllFeeStructuresQuery() : IRequest<IEnumerable<FeeStructureModel>>;
     public sealed record GetFeeStructureByIdQuery(Int32 Id) : IRequest<FeeStructureModel?>;
     public sealed record GetFeeStructureQuery(Request Request) : IRequest<Response>;
     public sealed record GetFeeStructureListProfileQuery(Request Request) : IRequest<Response>;
}
