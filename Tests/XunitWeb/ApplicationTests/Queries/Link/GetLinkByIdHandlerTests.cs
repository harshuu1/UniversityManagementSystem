using Application.Modules.Link.Queries;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.Link
{
    [Collection("Link")]
    public class GetLinkByIdHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetLinkByIdHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Valid Id

        [Fact]
        public async Task GetLinkById_ValidIdProvided_ReturnLink()
        {
            using var connection = Services.GetRequiredService<IDbConnection>();
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT TOP 1 Id FROM admin.Link";

            var id = cmd.ExecuteScalar();

            Assert.NotNull(id);

            var query = new LinkQueries.GetLinkByIdQuery(Convert.ToInt32(id));

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.Equal(Convert.ToInt32(id), result.ID);
        }

        #endregion


        #region 2 Invalid Id

        [Fact]
        public async Task GetLinkById_InvalidIdProvided_ReturnNull()
        {
            var query = new LinkQueries.GetLinkByIdQuery(999999);

            var result = await _mediator.Send(query);

            Assert.Null(result);
        }

        #endregion
    }
}