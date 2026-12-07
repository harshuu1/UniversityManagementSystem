using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Moq;
using DynamicFormBuilder.Controllers;
using Interface;
using Models;
using Infrastructure;
using Models.Request;
using Models.Response;
using Microsoft.AspNetCore.Mvc;

namespace XunitWeb
{
    public class FeeInvoiceLineControllerTests
    {
        private readonly Mock<IFeeInvoiceLine> _mockRepo;
        private readonly Mock<FeeInvoiceLineRule> _mockRule;
        private readonly FeeInvoiceLineController _controller;

        public FeeInvoiceLineControllerTests()
        {
            _mockRepo = new Mock<IFeeInvoiceLine>();
            _mockRule = new Mock<FeeInvoiceLineRule>();
            _controller = new FeeInvoiceLineController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_FeeInvoiceLine_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<FeeInvoiceLine> { new FeeInvoiceLine() };
            _mockRepo.Setup(repo => repo.GetAllFeeInvoiceLine()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllFeeInvoiceLine(), Times.Once);
        }

        [Fact]
        public async Task GetAll_FeeInvoiceLine_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllFeeInvoiceLine()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetFeeInvoiceLineById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedFeeInvoiceLine = new FeeInvoiceLine { ID = testId };
            _mockRepo.Setup(repo => repo.GetFeeInvoiceLineById(testId)).ReturnsAsync(expectedFeeInvoiceLine);

            // Act
            var result = await _controller.GetFeeInvoiceLineById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedFeeInvoiceLine, okResult.Value);
        }

        [Fact]
        public async Task GetFeeInvoiceLineById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetFeeInvoiceLineById(testId)).ReturnsAsync((FeeInvoiceLine)null);

            // Act
            var result = await _controller.GetFeeInvoiceLineById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetFeeInvoiceLineByFeeInvoiceId_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            int skip = 0;
            int take = 10;
            var expectedData = new List<FeeInvoiceLine> { new FeeInvoiceLine() };
            var pagedResult = new PagedResult<FeeInvoiceLine> { Data = expectedData, TotalCount = expectedData.Count };
            _mockRepo.Setup(repo => repo.GetFeeInvoiceLineByFeeInvoiceId(testId, skip, take)).ReturnsAsync(pagedResult);

            // Act
            var result = await _controller.GetFeeInvoiceLineByFeeInvoiceId(testId, skip, take);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<PagedResult<FeeInvoiceLine>>(okResult.Value);
            Assert.Equal(expectedData, returnValue.Data);
            Assert.True(returnValue.TotalCount > 0);
        }

        [Fact]
        public async Task GetFeeInvoiceLineByFeeInvoiceId_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            int skip = 0;
            int take = 10;
            _mockRepo.Setup(repo => repo.GetFeeInvoiceLineByFeeInvoiceId(testId, skip, take)).ReturnsAsync((PagedResult<FeeInvoiceLine>)null);

            // Act
            var result = await _controller.GetFeeInvoiceLineByFeeInvoiceId(testId, skip, take);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_FeeInvoiceLine_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newFeeInvoiceLine = new FeeInvoiceLine();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateFeeInvoiceLine(newFeeInvoiceLine)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newFeeInvoiceLine);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_FeeInvoiceLine_NullData_ReturnsBadRequest()
        {
            // Arrange
            FeeInvoiceLine nullFeeInvoiceLine = null;

            // Act
            var result = await _controller.Create(nullFeeInvoiceLine);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("FeeInvoiceLine data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveFeeInvoiceLineForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var feeinvoiceline = new FeeInvoiceLine();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveFeeInvoiceLineForm(feeinvoiceline)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveFeeInvoiceLineForm(feeinvoiceline);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveFeeInvoiceLineForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            FeeInvoiceLine nullFeeInvoiceLine = null;

            // Act
            var result = await _controller.SaveFeeInvoiceLineForm(nullFeeInvoiceLine);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveFeeInvoiceLineForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var feeinvoiceline = new FeeInvoiceLine();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveFeeInvoiceLineForm(feeinvoiceline)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveFeeInvoiceLineForm(feeinvoiceline);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
