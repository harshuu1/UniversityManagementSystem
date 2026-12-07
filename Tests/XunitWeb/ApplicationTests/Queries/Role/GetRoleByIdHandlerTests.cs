using Application.Modules.Role.Queries;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.Role
{
    [Collection("Role")]
    public class GetRoleByIdHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetRoleByIdHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Role Exists

        [Fact]
        public async Task Handle_ShouldReturnRole_WhenExists()
        {
            using var connection = Services.GetRequiredService<IDbConnection>();
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT TOP 1 Id FROM admin.Role";

            var id = cmd.ExecuteScalar();

            Assert.NotNull(id);

            var query = new GetRoleByIdQuery(Convert.ToInt32(id));

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.Equal(Convert.ToInt32(id), result!.ID);
        }

        #endregion


        #region 2 Role Does Not Exist

        [Fact]
        public async Task Handle_ShouldReturnNull_WhenNotExists()
        {
            var query = new GetRoleByIdQuery(999999);

            var result = await _mediator.Send(query);

            Assert.Null(result);
        }

        #endregion
    }
}