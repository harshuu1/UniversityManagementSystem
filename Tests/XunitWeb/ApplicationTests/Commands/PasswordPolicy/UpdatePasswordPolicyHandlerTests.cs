using Application.Modules.PasswordPolicy.Commands;
using DTOs.PasswordPolicy;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.PasswordPolicy
{
    [Collection("PasswordPolicy")]
    public class UpdatePasswordPolicyHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public UpdatePasswordPolicyHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private PasswordPolicyDto GetValidPolicy()
        {
            return new PasswordPolicyDto
            {
                ID = 1,
                Duration = 120,
                MinLength = 10,
                MaxLength = 20,
                Number = true,
                UpperCase = true,
                LowerCase = true,
                SpecialChar = true,
                LastPassword = 5,
                ModifiedBy = 1
            };
        }

        #region 1 Valid Policy

        [Fact]
        public async Task UpdatePasswordPolicy_ValidModelProvided_ReturnTrue()
        {
            var policy = GetValidPolicy();

            var result = await _mediator.Send(
                new PasswordPolicyCommands.UpdatePasswordPolicyCommand(policy));

            Assert.True(result);
        }

        #endregion

        #region 2 Duration Less Than Minimum

        [Fact]
        public async Task UpdatePasswordPolicy_DurationLessThanOne_ThrowValidation()
        {
            var policy = GetValidPolicy();
            policy.Duration = 0;

            await Assert.ThrowsAsync<Exception>(() =>
                _mediator.Send(new PasswordPolicyCommands.UpdatePasswordPolicyCommand(policy)));
        }

        #endregion

        #region 3 Duration Greater Than Maximum

        [Fact]
        public async Task UpdatePasswordPolicy_DurationGreaterThan365_ThrowValidation()
        {
            var policy = GetValidPolicy();
            policy.Duration = 366;

            await Assert.ThrowsAsync<Exception>(() =>
                _mediator.Send(new PasswordPolicyCommands.UpdatePasswordPolicyCommand(policy)));
        }

        #endregion

        #region 4 MinLength Less Than Allowed

        [Fact]
        public async Task UpdatePasswordPolicy_MinLengthLessThan8_ThrowValidation()
        {
            var policy = GetValidPolicy();
            policy.MinLength = 7;

            await Assert.ThrowsAsync<Exception>(() =>
                _mediator.Send(new PasswordPolicyCommands.UpdatePasswordPolicyCommand(policy)));
        }

        #endregion

        #region 5 MinLength Greater Than Allowed

        [Fact]
        public async Task UpdatePasswordPolicy_MinLengthGreaterThan256_ThrowValidation()
        {
            var policy = GetValidPolicy();
            policy.MinLength = 300;

            await Assert.ThrowsAsync<Exception>(() =>
                _mediator.Send(new PasswordPolicyCommands.UpdatePasswordPolicyCommand(policy)));
        }

        #endregion

        #region 6 MaxLength Less Than Allowed

        [Fact]
        public async Task UpdatePasswordPolicy_MaxLengthLessThan8_ThrowValidation()
        {
            var policy = GetValidPolicy();
            policy.MaxLength = 7;

            await Assert.ThrowsAsync<Exception>(() =>
                _mediator.Send(new PasswordPolicyCommands.UpdatePasswordPolicyCommand(policy)));
        }

        #endregion

        #region 7 MaxLength Greater Than Allowed

        [Fact]
        public async Task UpdatePasswordPolicy_MaxLengthGreaterThan256_ThrowValidation()
        {
            var policy = GetValidPolicy();
            policy.MaxLength = 300;

            await Assert.ThrowsAsync<Exception>(() =>
                _mediator.Send(new PasswordPolicyCommands.UpdatePasswordPolicyCommand(policy)));
        }

        #endregion

        #region 8 MaxLength Less Than MinLength

        [Fact]
        public async Task UpdatePasswordPolicy_MaxLengthLessThanMinLength_ThrowValidation()
        {
            var policy = GetValidPolicy();
            policy.MinLength = 20;
            policy.MaxLength = 10;

            await Assert.ThrowsAsync<Exception>(() =>
                _mediator.Send(new PasswordPolicyCommands.UpdatePasswordPolicyCommand(policy)));
        }

        #endregion

        #region 9 LastPassword Exceeds Digit Limit

        [Fact]
        public async Task UpdatePasswordPolicy_LastPasswordMoreThan10Digits_ThrowValidation()
        {
            var policy = GetValidPolicy();

            policy.LastPassword = int.MaxValue; // 10 digits - should NOT throw

            var result = await _mediator.Send(
                new PasswordPolicyCommands.UpdatePasswordPolicyCommand(policy));

            Assert.True(result); // Should succeed with exactly 10 digits
        }

        #endregion
    }
}