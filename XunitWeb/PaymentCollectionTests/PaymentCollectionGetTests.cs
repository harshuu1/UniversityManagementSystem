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
    public class PaymentCollectionControllerTests
    {
        private readonly Mock<IPaymentCollection> _mockRepo;
        private readonly Mock<PaymentCollectionRule> _mockRule;
        private readonly PaymentCollectionController _controller;

        public PaymentCollectionControllerTests()
        {
            _mockRepo = new Mock<IPaymentCollection>();
            _mockRule = new Mock<PaymentCollectionRule>();
            _controller = new PaymentCollectionController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_PaymentCollection_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<PaymentCollection> { new PaymentCollection() };
            _mockRepo.Setup(repo => repo.GetAllPaymentCollection()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllPaymentCollection(), Times.Once);
        }

        [Fact]
        public async Task GetAll_PaymentCollection_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllPaymentCollection()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetPaymentCollectionById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedPaymentCollection = new PaymentCollection { ID = testId };
            _mockRepo.Setup(repo => repo.GetPaymentCollectionById(testId)).ReturnsAsync(expectedPaymentCollection);

            // Act
            var result = await _controller.GetPaymentCollectionById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedPaymentCollection, okResult.Value);
        }

        [Fact]
        public async Task GetPaymentCollectionById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetPaymentCollectionById(testId)).ReturnsAsync((PaymentCollection)null);

            // Act
            var result = await _controller.GetPaymentCollectionById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_PaymentCollection_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newPaymentCollection = new PaymentCollection();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreatePaymentCollection(newPaymentCollection)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newPaymentCollection);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_PaymentCollection_NullData_ReturnsBadRequest()
        {
            // Arrange
            PaymentCollection nullPaymentCollection = null;

            // Act
            var result = await _controller.Create(nullPaymentCollection);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("PaymentCollection data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SavePaymentCollectionForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var paymentcollection = new PaymentCollection();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SavePaymentCollectionForm(paymentcollection)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SavePaymentCollectionForm(paymentcollection);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SavePaymentCollectionForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            PaymentCollection nullPaymentCollection = null;

            // Act
            var result = await _controller.SavePaymentCollectionForm(nullPaymentCollection);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SavePaymentCollectionForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var paymentcollection = new PaymentCollection();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SavePaymentCollectionForm(paymentcollection)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SavePaymentCollectionForm(paymentcollection);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
