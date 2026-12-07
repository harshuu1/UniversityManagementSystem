using Application.Modules.PredefinedQuery.Queries;
using Entities.Models.PredefinedQuery;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.PredefinedQuery
{
    [Collection("PredefiendQueryPrameter")]
    public class GetAllParametersHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetAllParametersHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Get All Parameters

        [Fact]
        public async Task GetAllParameters_ShouldReturnData()
        {
            // Arrange
            var query = new PredefinedQueryParameterQueries.GetAllParametersQuery();

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.IsAssignableFrom<IEnumerable<PredefinedQueryParameterModel>>(result);
        }

        #endregion

        #region 2 Get All Parameters - Not Empty (Optional Strong Assertion)

        [Fact]
        public async Task GetAllParameters_WhenDataExists_ShouldNotBeEmpty()
        {
            // Arrange
            var query = new PredefinedQueryParameterQueries.GetAllParametersQuery();

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result); // stronger validation
        }

        #endregion
    }
}