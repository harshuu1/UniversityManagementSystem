using Application.Modules.PasswordPolicy.Queries;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.PasswordPolicy
{
    [Collection("PasswordPolicy")]
    public class GetPasswordPolicyByIdHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetPasswordPolicyByIdHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Get Password Policy By Id When Exists

        [Fact]
        public async Task GetPasswordPolicyById_WhenPolicyExists_ShouldReturnPolicy()
        {
            var result = await _mediator.Send(
                new PasswordPolicyQueries.GetPasswordPolicyByIdQuery(1));

            Assert.NotNull(result);
            Assert.Equal(1, result.ID);
        }

        #endregion


        #region 2 Get Password Policy By Id When Not Exists

        [Fact]
        public async Task GetPasswordPolicyById_WhenPolicyDoesNotExist_ShouldReturnNull()
        {
            var result = await _mediator.Send(
                new PasswordPolicyQueries.GetPasswordPolicyByIdQuery(999999));

            Assert.Null(result);
        }

        #endregion
    }
}