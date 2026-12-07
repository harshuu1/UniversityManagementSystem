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
    public class FeeInvoiceControllerTests
    {
        private readonly Mock<IFeeInvoice> _mockRepo;
        private readonly Mock<FeeInvoiceRule> _mockRule;
        private readonly FeeInvoiceController _controller;

        public FeeInvoiceControllerTests()
        {
            _mockRepo = new Mock<IFeeInvoice>();
            _mockRule = new Mock<FeeInvoiceRule>();
            _controller = new FeeInvoiceController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_FeeInvoice_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<FeeInvoice> { new FeeInvoice() };
            _mockRepo.Setup(repo => repo.GetAllFeeInvoice()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllFeeInvoice(), Times.Once);
        }

        [Fact]
        public async Task GetAll_FeeInvoice_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllFeeInvoice()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetFeeInvoiceById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedFeeInvoice = new FeeInvoice { ID = testId };
            _mockRepo.Setup(repo => repo.GetFeeInvoiceById(testId)).ReturnsAsync(expectedFeeInvoice);

            // Act
            var result = await _controller.GetFeeInvoiceById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedFeeInvoice, okResult.Value);
        }

        [Fact]
        public async Task GetFeeInvoiceById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetFeeInvoiceById(testId)).ReturnsAsync((FeeInvoice)null);

            // Act
            var result = await _controller.GetFeeInvoiceById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_FeeInvoice_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newFeeInvoice = new FeeInvoice();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateFeeInvoice(newFeeInvoice)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newFeeInvoice);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_FeeInvoice_NullData_ReturnsBadRequest()
        {
            // Arrange
            FeeInvoice nullFeeInvoice = null;

            // Act
            var result = await _controller.Create(nullFeeInvoice);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("FeeInvoice data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveFeeInvoiceForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var feeinvoice = new FeeInvoice();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveFeeInvoiceForm(feeinvoice)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveFeeInvoiceForm(feeinvoice);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveFeeInvoiceForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            FeeInvoice nullFeeInvoice = null;

            // Act
            var result = await _controller.SaveFeeInvoiceForm(nullFeeInvoice);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveFeeInvoiceForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var feeinvoice = new FeeInvoice();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveFeeInvoiceForm(feeinvoice)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveFeeInvoiceForm(feeinvoice);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
