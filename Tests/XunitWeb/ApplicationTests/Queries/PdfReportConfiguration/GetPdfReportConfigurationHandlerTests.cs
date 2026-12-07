using Entities.Models.Request;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.PdfReportConfiguration.Queries.PdfReportConfigurationQuerie;

namespace XunitWeb.ApplicationTests.Queries.PdfReportConfiguration
{
    [Collection("PdfReportConfiguration")]
    public class GetPdfReportConfigurationsHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetPdfReportConfigurationsHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Normal Paging

        [Fact]
        public async Task GetPdfReportConfigurations_ShouldReturnPagedResponse()
        {
            var request = new Request
            {
                Skip = 0,
                Take = 10
            };

            var result = await _mediator.Send(new GetPdfReportConfigurationQuery(request));

            Assert.NotNull(result);
            Assert.NotNull(result.Data);
        }

        #endregion

        #region 2 Large Skip

        [Fact]
        public async Task GetPdfReportConfigurations_LargeSkip_ShouldReturnEmptyOrValidResponse()
        {
            var request = new Request
            {
                Skip = int.MaxValue,
                Take = 10
            };

            var result = await _mediator.Send(new GetPdfReportConfigurationQuery(request));

            Assert.NotNull(result);
        }

        #endregion
    }
}