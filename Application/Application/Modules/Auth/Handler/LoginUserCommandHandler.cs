using Application.Modules.Auth.Commands;
using DTOs.Auth;
using Interfaces;
using MediatR;

namespace Application.Modules.Auth.Handlers
{
    public class LoginUserCommandHandler(IAuth authRepository) : IRequestHandler<AuthCommands.LoginUserCommand, AuthDTO>
    {
        private readonly IAuth _authRepository = authRepository;

        public async Task<AuthDTO> Handle(
            AuthCommands.LoginUserCommand request,
            CancellationToken cancellationToken)
        {
            // Pass RememberMe through to repository so session expiry is set correctly
            return await _authRepository.AuthenticateUser(
                request.Request.Email,
                request.Request.Password,
                request.Request.RememberMe);
        }
    }
}

