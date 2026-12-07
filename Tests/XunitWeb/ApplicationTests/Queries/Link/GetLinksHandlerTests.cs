using Application.Modules.Link.Queries;
using Entities.Models.Request;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.Link
{
    [Collection("Link")]
    public class GetLinksHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetLinksHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Records Exist

        [Fact]
        public async Task GetLinks_RecordsExist_ReturnPagedResult()
        {
            using var connection = Services.GetRequiredService<IDbConnection>();
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT TOP 1 Id FROM admin.Link";

            var id = cmd.ExecuteScalar();

            Assert.NotNull(id);

            var request = new Request
            {
                Skip = 0,
                Take = 10
            };

            var query = new LinkQueries.GetLinksQuery(request);

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.NotNull(result.Data);
            Assert.True(result.Data.Count > 0);
        }

        #endregion


        #region 2 Filter Matches Nothing

        [Fact]
        public async Task GetLinks_FilterMatchesNothing_ReturnEmptyResult()
        {
            var request = new Request
            {
                Skip = int.MaxValue,
                Take = 10
            };

            var query = new LinkQueries.GetLinksQuery(request);

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.Empty(result.Data);
        }

        #endregion
    }
}