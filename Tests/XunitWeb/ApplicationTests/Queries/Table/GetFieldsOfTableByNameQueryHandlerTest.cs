//using Application.Modules.TableDefination.Queries;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.Table
//{
//    public class GetFieldsOfTableByNameQueryHandlerTest : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetFieldsOfTableByNameQueryHandlerTest()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task GetFieldsOfTableByName_ReturnsListOfFields()
//        {
//            var query = new TableDefinationQueries.GetFieldsOfTableByNameQuery("Invoice");

//            var result = await _mediator.Send(query);

//            Assert.NotNull(result);
//            Assert.IsType<List<string>>(result);
//            Assert.True(result.Count > 0);
//        }

//        [Fact]
//        public async Task GetFieldsOfTableByName_ContainsSpecificField()
//        {
//            var query = new TableDefinationQueries.GetFieldsOfTableByNameQuery("Invoice");
//            var result = await _mediator.Send(query);
//            Assert.Contains("ID", result);
//        }
//    }
//}