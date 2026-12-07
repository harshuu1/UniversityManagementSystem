//using Application.Modules.Link.Queries;
//using Dapper;
//using Entities.Models.Request;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using System.Data;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.EmailLogs.Queries.EmailLogsQueries;
//using DBContext = DapperDB.DapperDbContext.DbContext;

//namespace XunitWeb.ApplicationTests.Queries.EmailLog
//{
//    public class GetEmailLogsHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetEmailLogsHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task GetEmailLogs_ValidRequestProvided_ShouldReturnEmailLogs() 
//        {
//            //Arrange
//            var request = new Request
//            {
//                Skip = 0,
//                Take = 10
//            };

//            var query = new GetEmailLogsQuery(request);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);
//            Assert.NotNull(result.Data);
//            Assert.True(result.Data.Count > 0);
//        }

//        [Fact]
//        public async Task GetEmailLogs_ValidRequestProvided_shouldReturnEmpty()
//        {
//            //Arrange
//            var request = new Request
//            {
//                Skip = int.MaxValue, // forces empty result
//                Take = 10
//            };

//            var query = new GetEmailLogsQuery(request);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);
//            Assert.Empty(result.Data);
//        }
//    }
//}
