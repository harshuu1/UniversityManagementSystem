using Application.Modules.Link.Queries;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.Link
{
    [Collection("Link")]
    public class GetAllLinksHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetAllLinksHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Links Exist

        [Fact]
        public async Task GetAllLinks_LinksExist_ReturnNonEmptyList()
        {
            using var connection = Services.GetRequiredService<IDbConnection>();
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT TOP 1 Id FROM admin.Link";

            var id = cmd.ExecuteScalar();

            Assert.NotNull(id);

            var query = new LinkQueries.GetAllLinksQuery();

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.True(result.Count > 0);
        }

        #endregion


        #region 2 Should Return List

        [Fact]
        public async Task GetAllLinks_ShouldReturnList()
        {
            var query = new LinkQueries.GetAllLinksQuery();

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.IsAssignableFrom<List<Entities.Models.Link.LinkModel>>(result);
        }

        #endregion
    }
}