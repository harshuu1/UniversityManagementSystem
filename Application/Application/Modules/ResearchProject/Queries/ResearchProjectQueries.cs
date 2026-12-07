using DTOs.ResearchProject;
using Entities.Models.ResearchProject;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.ResearchProject.Queries
{
     public sealed record GetAllResearchProjectsQuery() : IRequest<IEnumerable<ResearchProjectModel>>;
     public sealed record GetResearchProjectByIdQuery(Int32 Id) : IRequest<ResearchProjectModel?>;
     public sealed record GetResearchProjectQuery(Request Request) : IRequest<Response>;
     public sealed record GetResearchProjectListProfileQuery(Request Request) : IRequest<Response>;
}
