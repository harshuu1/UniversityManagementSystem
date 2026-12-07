//using System;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using DTOs.ValueMapper;

//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.ValueMapper.Queries.GetValueMapperQueries;

//namespace XunitWeb.ApplicationTests.Queries.ValueMapper
//{
//    public class GetValueMapperQueryHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetValueMapperQueryHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }
//        #region test
//        [Fact]
//        public async Task GetValueMapperQuery_ReturnsResult_WhenSelectedIdsProvided()
//        {
//            var dto = new ValueMapperDTO
//            {
//                sourceTableName = "Invoice", //default client table name
//                selectedIds = new List<int> { 1, 2, 3 }
//            };
//            var query = new GetValuesMapper(dto);


//            var result = await _mediator.Send(query);

//            Assert.NotNull(result); 
//        }

//        [Fact]
//        public async Task GetValueMapperQuery_ReturnsResult_WhenSelectedIdsIsEmpty()
//        {
//            var dto = new ValueMapperDTO
//            {
//                sourceTableName = "Invoice",
//                selectedIds = new List<int>() // empty list
//            };
//            var query = new GetValuesMapper(dto);

//            var result = await _mediator.Send(query);


//            Assert.NotNull(result);
//        }

//        [Fact]
//        public async Task GetValueMapperQuery_ReturnsResult_WhenSelectedIdsIsNull()
//        {
//            var dto = new ValueMapperDTO
//            {
//                sourceTableName = "Invoice",
//                selectedIds = null
//            };
//            var query = new GetValuesMapper(dto);


//            var result = await _mediator.Send(query);


//            Assert.NotNull(result);
//        }

//        #endregion
//    }
//}