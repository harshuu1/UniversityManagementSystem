using Entities.Models.AppUser;
using Interfaces;
using MediatR;
using static Application.Modules.Auth.Queries.AuthQueries;

namespace Application.Modules.Auth.Handler;

public class GetSessionByIdHandler(IAuth repository) : IRequestHandler<GetSessionByIdQuery, UserSessionModel>
{
    public async Task<UserSessionModel> Handle(GetSessionByIdQuery request, CancellationToken cancellationToken) => await repository.GetSessionByIdAsync(request.SessionId);
}
