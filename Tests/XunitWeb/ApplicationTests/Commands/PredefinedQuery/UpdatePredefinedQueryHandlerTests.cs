using Application.Modules.PredefinedQuery.Commands;
using DTOs.PredefindQuery;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using XunitWeb.TestInfrastructures;
using static Application.Modules.PredefinedQuery.Commands.PredefinedQueryCommands;

namespace XunitWeb.ApplicationTests.Commands.PredefinedQuery
{
    [Collection("PredefinedQuery")]
    public class UpdateDynamicPredefinedQueryHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public UpdateDynamicPredefinedQueryHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private PredefinedQueryDto GetValidDto()
        {
            return new PredefinedQueryDto
            {
                Name = TestDataGenerator.QueryName(),
                DynamicQuery = "SELECT 1",
                QueryTypeId = 1,
                PageOffSet = 1,
                PageSize = 10,
                UsageDescription = "Test Query",
                QueryDescription = "Test Description"
            };
        }

        private async Task<int> CreateTestQuery()
        {
            var dto = GetValidDto();

            return await _mediator.Send(
                new CreatePredefinedQueryCommand(dto));
        }

        #region 1 Valid Update

        [Fact]
        public async Task UpdatePredefinedQuery_ValidModelProvided_ReturnTrue()
        {
            var id = await CreateTestQuery();

            var dto = GetValidDto();
            dto.Id = id;
            dto.Name = TestDataGenerator.QueryName();
            dto.DynamicQuery = "SELECT 2";

            var result = await _mediator.Send(
                new UpdateDynamicPredefinedQueryCommand(dto));

            Assert.True(result);
        }

        #endregion

        #region 2 Duplicate Name

        [Fact]
        public async Task UpdatePredefinedQuery_DuplicateNameProvided_ThrowValidation()
        {
            // Create first query with specific name
            var firstDto = GetValidDto();
            firstDto.Name = "UniqueQueryName123";
            var firstId = await _mediator.Send(
                new CreatePredefinedQueryCommand(firstDto));

            // Create second query
            var secondId = await CreateTestQuery();

            // Try to update second query to have first query's name
            var updateDto = GetValidDto();
            updateDto.Id = secondId;
            updateDto.Name = "UniqueQueryName123"; // Duplicate!

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new UpdateDynamicPredefinedQueryCommand(updateDto)));
        }

        #endregion

        #region 3 PageOffset Zero

        [Fact]
        public async Task UpdatePredefinedQuery_PageOffsetZero_ThrowValidation()
        {
            var id = await CreateTestQuery();

            var dto = GetValidDto();
            dto.Id = id;
            dto.PageOffSet = 0;

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(
                    new UpdateDynamicPredefinedQueryCommand(dto)));
        }

        #endregion

        #region 4 PageSize Zero

        [Fact]
        public async Task UpdatePredefinedQuery_PageSizeZero_ThrowValidation()
        {
            var id = await CreateTestQuery();

            var dto = GetValidDto();
            dto.Id = id;
            dto.PageSize = 0;

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(
                    new UpdateDynamicPredefinedQueryCommand(dto)));
        }

        #endregion

        #region 5 QueryType Three Skip Pagination

        [Fact]
        public async Task UpdatePredefinedQuery_QueryTypeThree_SkipPagination_ReturnTrue()
        {
            var id = await CreateTestQuery();

            var dto = GetValidDto();
            dto.Id = id;
            dto.QueryTypeId = 3;
            dto.DynamicQuery = "SELECT COUNT(*) FROM admin.Language";
            dto.PageOffSet = 0;
            dto.PageSize = 0;

            var result = await _mediator.Send(
                new UpdateDynamicPredefinedQueryCommand(dto));

            Assert.True(result);
        }

        #endregion

        #region 6 Query Does Not Exist

        [Fact]
        public async Task UpdatePredefinedQuery_QueryDoesNotExist_ThrowInvalidOperation()
        {
            var dto = GetValidDto();
            dto.Id = 999999;

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _mediator.Send(
                    new UpdateDynamicPredefinedQueryCommand(dto)));
        }

        #endregion

        #region 7 Name Required

        [Fact]
        public async Task UpdatePredefinedQuery_NameEmpty_ThrowValidation()
        {
            var id = await CreateTestQuery();

            var dto = GetValidDto();
            dto.Id = id;
            dto.Name = "";

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(
                    new UpdateDynamicPredefinedQueryCommand(dto));
            });
        }

        #endregion

        #region 8 DynamicQuery Required

        [Fact]
        public async Task UpdatePredefinedQuery_DynamicQueryEmpty_ThrowValidation()
        {
            var id = await CreateTestQuery();

            var dto = GetValidDto();
            dto.Id = id;
            dto.DynamicQuery = "";

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(
                    new UpdateDynamicPredefinedQueryCommand(dto));
            });
        }

        #endregion

        #region 9 QueryTypeId Required

        [Fact]
        public async Task UpdatePredefinedQuery_QueryTypeIdZero_ThrowValidation()
        {
            var id = await CreateTestQuery();

            var dto = GetValidDto();
            dto.Id = id;
            dto.QueryTypeId = 0;

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(
                    new UpdateDynamicPredefinedQueryCommand(dto));
            });
        }

        #endregion
    }
}