using Application.Modules.AppUser.Commands;
using DTOs.AppUser;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.AppUser
{
    [Collection("AppUser")]
    public class CreateAppUserHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public CreateAppUserHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private AppUserDTO GetValidUser()
        {
            return new AppUserDTO
            {
                FirstName = "Krishan",
                LastName = "Darji",
                Email = $"user{Guid.NewGuid()}@test.com",
                PhoneNo = "+919876543210",
                Password = "Valid@1235678",
                RoleId = 2,
                IsAutoPassword = false,
                IsAdministrator = true,
                IsActive = true
            };
        }

        #region 1 Valid User Creation

        [Fact]
        public async Task CreateAppUser_ValidModelProvided_ReturnCreatedId()
        {
            var dto = GetValidUser();

            var command = new AppUserCommands.CreateAppUserCommand(dto);

            var result = await _mediator.Send(command);

            Assert.True(result > 0);
        }

        #endregion

        #region 2 Email Required

        [Fact]
        public async Task CreateAppUser_EmailMissing_ThrowValidation()
        {
            var dto = GetValidUser();
            dto.Email = "";

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new AppUserCommands.CreateAppUserCommand(dto));
            });
        }

        #endregion

        #region 3 Invalid Email Format

        [Fact]
        public async Task CreateAppUser_InvalidEmail_ThrowValidation()
        {
            var dto = GetValidUser();
            dto.Email = "invalid-email";

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new AppUserCommands.CreateAppUserCommand(dto)));
        }

        #endregion

        #region 4 Duplicate Email

        [Fact]
        public async Task CreateAppUser_DuplicateEmail_ThrowInvalidOperation()
        {
            var dto = GetValidUser();

            await _mediator.Send(new AppUserCommands.CreateAppUserCommand(dto));

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _mediator.Send(new AppUserCommands.CreateAppUserCommand(dto)));
        }

        #endregion

        #region 5 Password Required When AutoPassword False

        [Fact]
        public async Task CreateAppUser_PasswordMissing_ThrowValidation()
        {
            var dto = GetValidUser();
            dto.Password = null;
            dto.IsAutoPassword = false;

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new AppUserCommands.CreateAppUserCommand(dto)));
        }

        #endregion

        #region 6 Password Only Spaces

        [Fact]
        public async Task CreateAppUser_PasswordOnlySpaces_ThrowValidation()
        {
            var dto = GetValidUser();
            dto.Password = "     ";

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new AppUserCommands.CreateAppUserCommand(dto)));
        }

        #endregion

        #region 7 Password Provided When AutoPassword True

        [Fact]
        public async Task CreateAppUser_PasswordProvidedWithAutoPassword_ThrowValidation()
        {
            var dto = GetValidUser();
            dto.IsAutoPassword = true;
            dto.Password = "ManualPassword";

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new AppUserCommands.CreateAppUserCommand(dto)));
        }

        #endregion

        #region 8 RoleId Invalid

        [Fact]
        public async Task CreateAppUser_RoleIdInvalid_ThrowValidation()
        {
            var dto = GetValidUser();
            dto.RoleId = 0;

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new AppUserCommands.CreateAppUserCommand(dto)));
        }

        #endregion

        #region 9 Phone Missing

        [Fact]
        public async Task CreateAppUser_PhoneMissing_ThrowValidation()
        {
            var dto = GetValidUser();
            dto.PhoneNo = "";

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new AppUserCommands.CreateAppUserCommand(dto)));
        }

        #endregion

        #region 10 Phone Without +

        [Fact]
        public async Task CreateAppUser_PhoneWithoutCountryCode_ThrowValidation()
        {
            var dto = GetValidUser();
            dto.PhoneNo = "9876543210";

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new AppUserCommands.CreateAppUserCommand(dto)));
        }

        #endregion

        #region 11 Phone Contains Letters

        [Fact]
        public async Task CreateAppUser_PhoneContainsLetters_ThrowValidation()
        {
            var dto = GetValidUser();
            dto.PhoneNo = "+91ABC12345";

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new AppUserCommands.CreateAppUserCommand(dto)));
        }

        #endregion

        #region 12 Phone All Zeros

        [Fact]
        public async Task CreateAppUser_PhoneAllZeros_ThrowValidation()
        {
            var dto = GetValidUser();
            dto.PhoneNo = "+000000000000";

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new AppUserCommands.CreateAppUserCommand(dto)));
        }

        #endregion
    }
}