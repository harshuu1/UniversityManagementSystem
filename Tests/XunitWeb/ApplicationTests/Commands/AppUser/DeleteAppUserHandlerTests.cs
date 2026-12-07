using Application.Modules.AppUser.Commands;
using DTOs.AppUser;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.AppUser
{
    [Collection("AppUser")]
    public class DeleteAppUserHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public DeleteAppUserHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Valid Delete

        [Fact]
        public async Task DeleteAppUser_ValidId_ReturnTrue()
        {
            // Create a user to delete (don't hardcode Id=3!)
            var createDto = new AppUserDTO
            {
                FirstName = "ToDelete",
                LastName = "User",
                Email = $"delete{Guid.NewGuid()}@test.com",
                PhoneNo = "+919876543210",
                Password = "Test@123456",
                RoleId = 2,
                IsAutoPassword = false,
                IsAdministrator = false,
                IsActive = true
            };

            var createCommand = new AppUserCommands.CreateAppUserCommand(createDto);
            int createdId = await _mediator.Send(createCommand);

            // Now delete it
            var command = new AppUserCommands.DeleteAppUserCommand(createdId);
            var result = await _mediator.Send(command);

            Assert.True(result);
        }

        #endregion

        #region 2 Invalid Id (0)

        [Fact]
        public async Task DeleteAppUser_IdZero_ReturnFalse()
        {
            int id = 0;

            var command = new AppUserCommands.DeleteAppUserCommand(id);

            var result = await _mediator.Send(command);

            Assert.False(result);
        }

        #endregion

        #region 3 User Not Found

        [Fact]
        public async Task DeleteAppUser_UserNotFound_ReturnFalse()
        {
            int id = 99999;

            var command = new AppUserCommands.DeleteAppUserCommand(id);

            var result = await _mediator.Send(command);

            Assert.False(result);
        }

        #endregion
    }
}