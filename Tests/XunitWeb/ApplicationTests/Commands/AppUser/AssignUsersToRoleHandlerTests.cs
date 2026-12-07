using Application.Modules.AppUser.Commands;
using Entities.Models.AppUser;
using Entities.Models.Request;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.AppUser
{
    [Collection("AppUser")]
    public class AssignUsersToRoleHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public AssignUsersToRoleHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private AssignUsersRequest GetValidModel()
        {
            return new AssignUsersRequest
            {
                RoleId = 2,
                UserIds = new List<int> { 1, 2 }
            };
        }

        #region 1 Valid Assignment

        [Fact]
        public async Task AssignUsersToRole_ValidModelProvided_ReturnUpdatedCount()
        {
            var model = GetValidModel();

            var command = new AppUserCommands.AssignUsersToRoleCommand(model);

            var result = await _mediator.Send(command);

            Assert.True(result >= 0);
        }

        #endregion

        #region 2 UserIds Empty

        [Fact]
        public async Task AssignUsersToRole_UserIdsEmpty_ThrowValidation()
        {
            var model = new AssignUsersRequest
            {
                RoleId = 2,
                UserIds = new List<int>()
            };

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(model);
                await _mediator.Send(new AppUserCommands.AssignUsersToRoleCommand(model));
            });
        }

        #endregion

        #region 3 UserIds Null

        [Fact]
        public async Task AssignUsersToRole_UserIdsNull_ThrowValidation()
        {
            var model = new AssignUsersRequest
            {
                RoleId = 2,
                UserIds = null
            };

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(model);
                await _mediator.Send(new AppUserCommands.AssignUsersToRoleCommand(model));
            });
        }

        #endregion

        #region 4 RoleId Admin (1)

        [Fact]
        public async Task AssignUsersToRole_RoleIdAdmin_ThrowArgumentOutOfRange()
        {
            var model = new AssignUsersRequest
            {
                RoleId = 1,
                UserIds = new List<int> { 1 }
            };

            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
                _mediator.Send(new AppUserCommands.AssignUsersToRoleCommand(model)));
        }

        #endregion
    }
}