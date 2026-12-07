using DTOs.Link;
using Entities.Models.Link;
using Entities.Models.Request;
using Entities.Models.Response; 
using MediatR;

namespace Application.Modules.Link.Queries
{
    public class LinkQueries
    {
        // Gets a paginated and filtered list of links.
        public sealed record GetLinksQuery(Request Request) : IRequest<Response>;

        // Gets a single link by its unique ID.
        public sealed record GetLinkByIdQuery(int Id) : IRequest<LinkDto?>;

        // Gets all links without pagination or filters.
        public sealed record GetAllLinksQuery() : IRequest<List<LinkModel>>;

        // Gets dashboard-specific links for a given link or user ID.
        public sealed record GetDashboardLinksQuery(int Id) : IRequest<List<LinkModel>>;

        // Gets usage details or statistics related to a specific link.
        public sealed record GetLinkUsageQuery(int LinkId) : IRequest<object>;
    }
}
