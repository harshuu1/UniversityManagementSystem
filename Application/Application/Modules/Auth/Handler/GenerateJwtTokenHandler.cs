using Interfaces;
using MediatR;
using static Application.Modules.Auth.Queries.AuthQueries;

namespace Application.Modules.Auth.Handler;

public class GenerateJwtTokenHandler(IAuth repository) : IRequestHandler<GenerateJwtTokenQuery, string>
{
    public async Task<string> Handle(GenerateJwtTokenQuery request, CancellationToken cancellationToken)
        => await repository.GenerateJwtToken(request.User, request.IsPasswordExpired);

}