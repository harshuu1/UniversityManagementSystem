//using Application.Modules.PredefinedQuery.Queries;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using System.Linq;
//using System.Threading.Tasks;
//using Xunit;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.PredefinedQuery.Queries.PredefinedQueryQueries;

//namespace XunitWeb.ApplicationTests.Queries.QueryType
//{
//    public class GetAllQueryTypesHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetAllQueryTypesHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task GetAllQueryTypes_WhenQueryTypesExist_ShouldReturnQueryTypes()
//        {
//            // Arrange
//            var query = new GetAllQueryTypesQuery();

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);
//            Assert.NotEmpty(result); 

//            // Optional: verify some properties of first item
//            var firstItem = result.First();
//            Assert.False(string.IsNullOrWhiteSpace(firstItem.Name));
//        }

//        [Fact]
//        public async Task GetAllQueryTypes_WhenNoQueryTypesExist_ShouldReturnEmptyList()
//        {
//            // Arrange
//            var query = new GetAllQueryTypesQuery();

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);
//            Assert.Empty(result); // ensures meaningful assertion if no data exists
//        }
//    }
//}
