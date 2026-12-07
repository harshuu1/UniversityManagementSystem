using DTOs.Designation;
using Entities.Models.Designation;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.Designation.Queries
{
     public sealed record GetAllDesignationsQuery() : IRequest<IEnumerable<DesignationModel>>;
     public sealed record GetDesignationByIdQuery(Int32 Id) : IRequest<DesignationModel?>;
     public sealed record GetDesignationQuery(Request Request) : IRequest<Response>;
     public sealed record GetDesignationListProfileQuery(Request Request) : IRequest<Response>;
}
