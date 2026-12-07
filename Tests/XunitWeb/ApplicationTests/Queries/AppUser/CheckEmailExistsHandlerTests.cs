using Application.Modules.AppUser.Queries;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.AppUser
{
    [Collection("AppUser")]
    public class CheckEmailExistsHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;
        private readonly IDbConnection _connection;

        public CheckEmailExistsHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
            _connection = Services.GetRequiredService<IDbConnection>();
        }

        private (string Email, int Id) GetExistingUser()
        {
            _connection.Open();

            var cmd = _connection.CreateCommand();
            cmd.CommandText = "SELECT TOP 1 Id, Email FROM admin.AppUser";

            using var reader = cmd.ExecuteReader();
            reader.Read();

            var id = reader.GetInt32(0);
            var email = reader.GetString(1);

            _connection.Close();

            return (email, id);
        }

        #region 1 Email Exists With Different User

        [Fact]
        public async Task CheckEmailExists_EmailExistsDifferentUser_ReturnTrue()
        {
            var user = GetExistingUser();

            var query = new AppUserQueries.CheckEmailExistsQuery(user.Email, user.Id + 1);

            var result = await _mediator.Send(query);

            Assert.True(result);
        }

        #endregion

        #region 2 Email Does Not Exist

        [Fact]
        public async Task CheckEmailExists_EmailNotExists_ReturnFalse()
        {
            string email = $"new{Guid.NewGuid()}@test.com";

            var query = new AppUserQueries.CheckEmailExistsQuery(email);

            var result = await _mediator.Send(query);

            Assert.False(result);
        }

        #endregion

        #region 3 Email Matches Same User

        [Fact]
        public async Task CheckEmailExists_EmailMatchesSameUser_ReturnFalse()
        {
            var user = GetExistingUser();

            var query = new AppUserQueries.CheckEmailExistsQuery(user.Email, user.Id);

            var result = await _mediator.Send(query);

            Assert.False(result);
        }

        #endregion
    }
}