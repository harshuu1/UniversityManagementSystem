using Entities.Models.Response;
using Interfaces;
using MediatR;
using static Application.Modules.AppUser.Queries.AppUserQueries;

namespace Application.Modules.AppUser.Handler;

public class GetAppUserHandler(IAppUser repository) : IRequestHandler<GetFilteredUsersQuery, Response>
{
    public async Task<Response> Handle(GetFilteredUsersQuery request, CancellationToken cancellationToken)
    {
        var result = await repository.GetPagedListAsync(request.Request);
        var aggregates = new Dictionary<string, Dictionary<string, string>>();
        //return new Response(result.Data, aggregates, result.Data.Count);
        return new Response(result.Data, aggregates, result.Total);
    }
}
