using DTOs.ResearchPublication;
using Entities.Models.ResearchPublication;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.ResearchPublication.Queries
{
     public sealed record GetAllResearchPublicationsQuery() : IRequest<IEnumerable<ResearchPublicationModel>>;
     public sealed record GetResearchPublicationByIdQuery(Int32 Id) : IRequest<ResearchPublicationModel?>;
     public sealed record GetResearchPublicationQuery(Request Request) : IRequest<Response>;
     public sealed record GetResearchPublicationListProfileQuery(Request Request) : IRequest<Response>;
}
