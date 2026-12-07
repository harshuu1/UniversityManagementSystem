using Application.Modules.Auth.Commands;
using DTOs.Auth;
using Entities.Models.AppUser;
using Entities.Models.Request;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.AppUser
{
    [Collection("AppUser")]
    public class LoginUserHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public LoginUserHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Valid Credentials

        [Fact]
        public async Task Handle_ShouldReturnAuthUser_CredentialsAreValid()
        {
            var request = new LoginRequest
            {
                Email = "test@test.com",
                Password = "123456" 
            };

            var command = new AuthCommands.LoginUserCommand(request);

            var result = await _mediator.Send(command, CancellationToken.None);

            Assert.NotNull(result);
            Assert.IsType<AuthDTO>(result);
            Assert.NotNull(((AuthDTO)result).Token);
            Assert.Equal("test@test.com", ((AuthDTO)result).Email);
        }

        #endregion

        #region 2 Invalid Credentials

        [Fact]
        public async Task Handle_ShouldThrowUnauthorizedAccess_CredentialsAreInvalid()
        {
            var request = new LoginRequest
            {
                Email = "wrong@test.com",
                Password = "badpass"
            };

            var command = new AuthCommands.LoginUserCommand(request);

            var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                _mediator.Send(command, CancellationToken.None)
            );

            Assert.Contains("incorrect", exception.Message);
        }

        #endregion

        #region 3 Email Required

        [Fact]
        public async Task LoginUser_EmailMissing_ThrowUnauthorizedAccess()
        {
            var request = new LoginRequest
            {
                Email = "",
                Password = "123456"
            };

            var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                _mediator.Send(new AuthCommands.LoginUserCommand(request))
            );

            Assert.Contains("incorrect", exception.Message);
        }

        #endregion

        #region 4 Password Required

        [Fact]
        public async Task LoginUser_PasswordMissing_ThrowUnauthorizedAccess()
        {
            var request = new LoginRequest
            {
                Email = "test@test.com",
                Password = ""
            };

            var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                _mediator.Send(new AuthCommands.LoginUserCommand(request))
            );

            Assert.Contains("incorrect", exception.Message);
        }

        #endregion
    }
}