using Application.Modules.AppUser.Commands;
using DTOs.AppUser;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using System.Data;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.AppUser
{
    [Collection("AppUser")]
    public class UpdateAppUserHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;
        private readonly IDbConnection _connection;

        public UpdateAppUserHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
            _connection = Services.GetRequiredService<IDbConnection>();
        }

        private int GetExistingUserId()
        {
            _connection.Open();

            var cmd = _connection.CreateCommand();
            cmd.CommandText = "SELECT TOP 1 Id FROM admin.AppUser WHERE Id > 2 ORDER BY Id";

            var id = cmd.ExecuteScalar();

            _connection.Close();

            if (id == null)
                throw new Exception("No test users available (Id > 3). Seed additional users.");

            return Convert.ToInt32(id);
        }

        private AppUserDTO GetValidUser()
        {
            return new AppUserDTO
            {
                FirstName = "Krishan",
                LastName = "Darji",
                Email = $"update{Guid.NewGuid()}@mail.com",
                PhoneNo = "+919876543210",
                RoleId = 1,
                IsActive = true,
                IsAdministrator = true  ,
                Password = null
            };
        }

        #region 1 Valid Update

        [Fact]
        public async Task UpdateAppUser_ValidModelProvided_ReturnTrue()
        {
            var dto = GetValidUser();
            dto.ID = GetExistingUserId();

            var command = new AppUserCommands.UpdateAppUserCommand(dto);

            var result = await _mediator.Send(command);

            Assert.True(result);
        }

        #endregion

        #region 2 UserId Missing

        [Fact]
        public async Task UpdateAppUser_IdZero_ThrowArgumentOutOfRange()
        {
            var dto = GetValidUser();
            dto.ID = 0;

            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
                _mediator.Send(new AppUserCommands.UpdateAppUserCommand(dto)));
        }

        #endregion

        #region 3 Password Provided

        [Fact]
        public async Task UpdateAppUser_PasswordProvided_ThrowValidation()
        {
            var dto = GetValidUser();
            dto.ID = GetExistingUserId();
            dto.Password = "NewPassword123";

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new AppUserCommands.UpdateAppUserCommand(dto)));
        }

        #endregion

        [Fact]
        public async Task UpdateAppUser_PhoneMissing_ThrowValidation()
        {
            var dto = GetValidUser();
            dto.ID = GetExistingUserId();
            dto.PhoneNo = "";

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new AppUserCommands.UpdateAppUserCommand(dto));
            });
        }

        #region 5 Phone Without Country Code

        [Fact]
        public async Task UpdateAppUser_PhoneWithoutPlusPrefix_ThrowValidation()
        {
            var dto = GetValidUser();
            dto.ID = GetExistingUserId();
            dto.PhoneNo = "9876543210";

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new AppUserCommands.UpdateAppUserCommand(dto)));
        }

        #endregion

        #region 6 Phone Contains Letters

        [Fact]
        public async Task UpdateAppUser_PhoneContainsLetters_ThrowValidation()
        {
            var dto = GetValidUser();
            dto.ID = GetExistingUserId();
            dto.PhoneNo = "+91ABC12345";

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new AppUserCommands.UpdateAppUserCommand(dto)));
        }

        #endregion

        #region 7 Phone Too Short

        [Fact]
        public async Task UpdateAppUser_PhoneTooShort_ThrowValidation()
        {
            var dto = GetValidUser();
            dto.ID = GetExistingUserId();
            dto.PhoneNo = "+91123";

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new AppUserCommands.UpdateAppUserCommand(dto)));
        }

        #endregion

        #region 8 Phone Too Long

        [Fact]
        public async Task UpdateAppUser_PhoneTooLong_ThrowValidation()
        {
            var dto = GetValidUser();
            dto.ID = GetExistingUserId();
            dto.PhoneNo = "+911234567890123456";

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new AppUserCommands.UpdateAppUserCommand(dto)));
        }

        #endregion

        #region 9 Phone All Zeros

        [Fact]
        public async Task UpdateAppUser_PhoneAllZeros_ThrowValidation()
        {
            var dto = GetValidUser();
            dto.ID = GetExistingUserId();
            dto.PhoneNo = "+000000000000";

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new AppUserCommands.UpdateAppUserCommand(dto)));
        }

        #endregion
    }
}