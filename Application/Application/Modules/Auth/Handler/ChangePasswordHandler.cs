using Interfaces;
using MediatR;
using Services;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.Auth.Commands.AuthCommands;

namespace Application.Modules.Auth.Handler;

public class ChangePasswordHandler(
    IAuth repository,
    IPasswordValidationService passwordValidationService)
    : IRequestHandler<ChangePasswordCommand, string>
{
    public async Task<string> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        await passwordValidationService.ValidatePasswordWithPolicyAsync(request.Request.NewPassword, "New Password");

        return await repository.ChangePasswordAsync(
            request.CurrentUserId,
            request.Request.NewPassword,
            request.IsAdminChange
        );
    }
}