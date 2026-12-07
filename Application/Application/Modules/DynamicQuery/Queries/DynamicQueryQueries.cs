using Entities.Models.DynamicQuery;
using MediatR;

namespace Application.Modules.DynamicQuery.Queries
{
    // Execute Dynamic Query
    public sealed record DynamicQueryQueries(DynamicQueryModel Request) : IRequest<QueryResponseModel>;
}
