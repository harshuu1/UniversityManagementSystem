//using Application.Modules.FieldDefinition.Queries;
//using DTOs.FieldDefination;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.FieldDefinition
//{
//    public class GetFieldsByTableHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetFieldsByTableHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task ReturnFields_WhenTableIdExists()
//        {
//            int tableId = 1;
//            var query = new FieldDefinitionQueries.GetFieldsByTableQuery(tableId);

//            var result = await _mediator.Send(query);

//            Assert.NotNull(result);
//            Assert.NotEmpty(result);
//        }

//        [Fact]
//        public async Task ReturnListOfFieldDefinition()
//        {
//            int tableId = 1;
//            var query = new FieldDefinitionQueries.GetFieldsByTableQuery(tableId);

//            var result = await _mediator.Send(query);

//            Assert.All(result, item =>
//            {
//                Assert.IsType<FieldDefinitionDto>(item);
//                Assert.True(item.Id > 0);
//                Assert.False(string.IsNullOrWhiteSpace(item.Name));
//            });
//        }

//        [Fact]
//        public async Task ReturnEmptyList_WhenTableIdDoesNotExist()
//        {
//            int tableId = 999999;
//            var query = new FieldDefinitionQueries.GetFieldsByTableQuery(tableId);

//            var result = await _mediator.Send(query);

//            Assert.NotNull(result);
//            Assert.Empty(result);
//        }

//        [Fact]
//        public async Task ContainExpectedFields_ForKnownTable()
//        {
//            int tableId = 1;
//            var query = new FieldDefinitionQueries.GetFieldsByTableQuery(tableId);

//            var result = (await _mediator.Send(query)).ToList();

//            Assert.Contains(result, x => x.Id == 1 && x.Name == "CreatedDate");
//            Assert.Contains(result, x => x.Id == 2 && x.Name == "IsActive");
//        }
//    }
//}