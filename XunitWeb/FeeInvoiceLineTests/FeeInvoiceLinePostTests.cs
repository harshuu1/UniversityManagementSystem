using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using DynamicFormBuilder.Controllers;
using Interface;
using Models;
using Models.Request;
using Models.Response;
using Infrastructure;

namespace XunitWeb
{
    public class FeeInvoiceLinePostTests
    {
        private readonly Mock<IFeeInvoiceLine> _mockRepo;
        private readonly Mock<FeeInvoiceLineRule> _mockRule;
        private readonly FeeInvoiceLineController _controller;

        public FeeInvoiceLinePostTests()
        {
            _mockRepo = new Mock<IFeeInvoiceLine>();
            _mockRule = new Mock<FeeInvoiceLineRule>();
            _controller = new FeeInvoiceLineController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_FeeInvoiceLine_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<FeeInvoiceLine> { new FeeInvoiceLine() };
            _mockRepo.Setup(repo => repo.GetAllFeeInvoiceLine()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<FeeInvoiceLine>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetFeeInvoiceLineById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testFeeInvoiceLine = new FeeInvoiceLine();
            _mockRepo.Setup(repo => repo.GetFeeInvoiceLineById(testId)).ReturnsAsync(testFeeInvoiceLine);

            // Act
            var result = await _controller.GetFeeInvoiceLineById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<FeeInvoiceLine>(okResult.Value);
        }

        [Fact]
        public async Task GetFeeInvoiceLineById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetFeeInvoiceLineById(testId)).ReturnsAsync((FeeInvoiceLine)null);

            // Act
            var result = await _controller.GetFeeInvoiceLineById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region GetFeeInvoiceLineByFeeInvoiceId Tests

        [Fact]
        public async Task GetFeeInvoiceLineByFeeInvoiceId_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            int skip = 0;
            int take = 10;
            var testData = new List<FeeInvoiceLine> { new FeeInvoiceLine() };
            var pagedResult = new PagedResult<FeeInvoiceLine> { Data = testData, TotalCount = testData.Count };
            _mockRepo.Setup(repo => repo.GetFeeInvoiceLineByFeeInvoiceId(testId, skip, take)).ReturnsAsync(pagedResult);

            // Act
            var result = await _controller.GetFeeInvoiceLineByFeeInvoiceId(testId, skip, take);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<PagedResult<FeeInvoiceLine>>(okResult.Value);
            var returnValue = okResult.Value as PagedResult<FeeInvoiceLine>;
            Assert.NotNull(returnValue);
            Assert.True(returnValue.TotalCount > 0);
        }

        [Fact]
        public async Task GetFeeInvoiceLineByFeeInvoiceId_WithInvalidId_ReturnsNotFound()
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

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_FeeInvoiceLine_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testFeeInvoiceLine = new FeeInvoiceLine();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateFeeInvoiceLine(It.IsAny<FeeInvoiceLine>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testFeeInvoiceLine);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_FeeInvoiceLine_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateFeeInvoiceLine_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testFeeInvoiceLine = new FeeInvoiceLine();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateFeeInvoiceLine(It.IsAny<FeeInvoiceLine>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateFeeInvoiceLine(testFeeInvoiceLine);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateFeeInvoiceLine_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testFeeInvoiceLine = new FeeInvoiceLine();
            _mockRepo.Setup(repo => repo.UpdateFeeInvoiceLine(It.IsAny<FeeInvoiceLine>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateFeeInvoiceLine(testFeeInvoiceLine);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveFeeInvoiceLineForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testFeeInvoiceLine = new FeeInvoiceLine();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveFeeInvoiceLineForm(It.IsAny<FeeInvoiceLine>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveFeeInvoiceLineForm(testFeeInvoiceLine);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveFeeInvoiceLineForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveFeeInvoiceLineForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveFeeInvoiceLineForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testFeeInvoiceLine = new FeeInvoiceLine();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveFeeInvoiceLineForm(It.IsAny<FeeInvoiceLine>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveFeeInvoiceLineForm(testFeeInvoiceLine);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
