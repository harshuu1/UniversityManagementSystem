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
    public class FeeInvoicePostTests
    {
        private readonly Mock<IFeeInvoice> _mockRepo;
        private readonly Mock<FeeInvoiceRule> _mockRule;
        private readonly FeeInvoiceController _controller;

        public FeeInvoicePostTests()
        {
            _mockRepo = new Mock<IFeeInvoice>();
            _mockRule = new Mock<FeeInvoiceRule>();
            _controller = new FeeInvoiceController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_FeeInvoice_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<FeeInvoice> { new FeeInvoice() };
            _mockRepo.Setup(repo => repo.GetAllFeeInvoice()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<FeeInvoice>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetFeeInvoiceById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testFeeInvoice = new FeeInvoice();
            _mockRepo.Setup(repo => repo.GetFeeInvoiceById(testId)).ReturnsAsync(testFeeInvoice);

            // Act
            var result = await _controller.GetFeeInvoiceById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<FeeInvoice>(okResult.Value);
        }

        [Fact]
        public async Task GetFeeInvoiceById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetFeeInvoiceById(testId)).ReturnsAsync((FeeInvoice)null);

            // Act
            var result = await _controller.GetFeeInvoiceById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_FeeInvoice_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testFeeInvoice = new FeeInvoice();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateFeeInvoice(It.IsAny<FeeInvoice>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testFeeInvoice);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_FeeInvoice_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateFeeInvoice_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testFeeInvoice = new FeeInvoice();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateFeeInvoice(It.IsAny<FeeInvoice>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateFeeInvoice(testFeeInvoice);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateFeeInvoice_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testFeeInvoice = new FeeInvoice();
            _mockRepo.Setup(repo => repo.UpdateFeeInvoice(It.IsAny<FeeInvoice>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateFeeInvoice(testFeeInvoice);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveFeeInvoiceForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testFeeInvoice = new FeeInvoice();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveFeeInvoiceForm(It.IsAny<FeeInvoice>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveFeeInvoiceForm(testFeeInvoice);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveFeeInvoiceForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveFeeInvoiceForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveFeeInvoiceForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testFeeInvoice = new FeeInvoice();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveFeeInvoiceForm(It.IsAny<FeeInvoice>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveFeeInvoiceForm(testFeeInvoice);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
