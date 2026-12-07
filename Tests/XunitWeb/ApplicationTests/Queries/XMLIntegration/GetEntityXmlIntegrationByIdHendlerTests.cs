//using Application.Modules.XMLIntegration.Queries;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.XMLIntegration
//{
//    public class GetEntityXmlIntegrationByIdHendlerTests:BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetEntityXmlIntegrationByIdHendlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task GetEntityByIdAsync_ReturnsXmlIntegration_WhenExists()
//        {
//            // ID must exist (based on your seed data)
//            int headerId = 3;
//            var query = new XmlIntegrationQueries.GetEntityByIdQuery(headerId);

//            var result = await _mediator.Send(query);

//            Assert.NotNull(result);
//            Assert.Equal(3, headerId);
//        }

//        [Fact]
//        public async Task GetEntityByIdAsync_ReturnsNull_WhenNotExists()
//        {
//            var query = new XmlIntegrationQueries.GetEntityByIdQuery(999999);

//            var result = await _mediator.Send(query);

//            Assert.Null(result);
//        }
//    }
//}
