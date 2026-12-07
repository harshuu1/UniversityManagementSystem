using Application.Modules.PasswordPolicy.Queries;
using Entities.Models.Request;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.PasswordPolicy
{
    [Collection("PasswordPolicy")]
    public class GetPasswordPoliciesHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetPasswordPoliciesHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private Request GetValidRequest()
        {
            return new Request
            {
                Skip = 0,
                Take = 10
            };
        }

        #region 1 Get Password Policies When Records Exist

        [Fact]
        public async Task GetPasswordPolicies_WhenRecordsExist_ShouldReturnPolicies()
        {
            var request = GetValidRequest();

            var result = await _mediator.Send(
                new PasswordPolicyQueries.GetPasswordPoliciesQuery(request));

            Assert.NotNull(result);
            Assert.NotNull(result.Data);
            Assert.True(result.Data.Count > 0);
        }

        #endregion


        #region 2 Get Password Policies When No Records Match

        [Fact]
        public async Task GetPasswordPolicies_WhenFilterMatchesNothing_ShouldReturnEmptyResult()
        {
            var request = new Request
            {
                Skip = int.MaxValue,
                Take = 10
            };

            var result = await _mediator.Send(
                new PasswordPolicyQueries.GetPasswordPoliciesQuery(request));

            Assert.NotNull(result);
            Assert.NotNull(result.Data);
            Assert.Empty(result.Data);
        }

        #endregion
    }
}