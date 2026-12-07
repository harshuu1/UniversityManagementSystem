//using Application.Modules.TableDefination.Queries;
//using Entities.Models.Table;
//using MediatR;
//using Xunit;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.Table
//{
//    public class GetTablesHandlerTest : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetTablesHandlerTest()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }
//        [Fact]
//        public async Task Handle_ShouldReturnListOfTables()
//        {
//            // Arrange
//            var query = new TableDefinationQueries.GetTablesQuery();

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);
//            Assert.IsType<List<TableModel>>(result);
//            Assert.NotEmpty(result);
//        }

//        [Fact]
//        public async Task Handle_ShouldContainInvoiceTable()
//        {
//            // Arrange
//            var query = new TableDefinationQueries.GetTablesQuery();

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.Contains(result, t => t.Name == "Invoice");
//        }
//    }
//}
