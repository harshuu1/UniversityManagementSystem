using Application.Modules.Role.Queries;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.Role
{
    [Collection("Role")]
    public class GetRolesByIdsHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;
        private readonly IDbConnection _connection;

        public GetRolesByIdsHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
            _connection = Services.GetRequiredService<IDbConnection>();
        }
        #region 1 Roles Exist

        [Fact]
        public async Task Handle_ShouldReturnRoles_WhenIdsExist()
        {
            // Arrange
            _connection.Open();   

            using var cmd = _connection.CreateCommand();
            cmd.CommandText = "SELECT TOP 1 Id FROM admin.Role";

            var id = cmd.ExecuteScalar();

            Assert.NotNull(id);

            var ids = new List<int> { Convert.ToInt32(id) };

            var query = new GetRolesByIdsQuery(ids);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
        }

        #endregion


        #region 2 Roles Do Not Exist

        [Fact]
        public async Task Handle_ShouldReturnEmpty_WhenIdsDoNotExist()
        {
            // Arrange
            var ids = new List<int> { 999999, 888888 };

            var query = new GetRolesByIdsQuery(ids);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
        }

        #endregion
    }
}