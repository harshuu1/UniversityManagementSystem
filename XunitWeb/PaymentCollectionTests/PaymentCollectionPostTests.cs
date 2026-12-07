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
    public class PaymentCollectionPostTests
    {
        private readonly Mock<IPaymentCollection> _mockRepo;
        private readonly Mock<PaymentCollectionRule> _mockRule;
        private readonly PaymentCollectionController _controller;

        public PaymentCollectionPostTests()
        {
            _mockRepo = new Mock<IPaymentCollection>();
            _mockRule = new Mock<PaymentCollectionRule>();
            _controller = new PaymentCollectionController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_PaymentCollection_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<PaymentCollection> { new PaymentCollection() };
            _mockRepo.Setup(repo => repo.GetAllPaymentCollection()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<PaymentCollection>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetPaymentCollectionById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testPaymentCollection = new PaymentCollection();
            _mockRepo.Setup(repo => repo.GetPaymentCollectionById(testId)).ReturnsAsync(testPaymentCollection);

            // Act
            var result = await _controller.GetPaymentCollectionById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<PaymentCollection>(okResult.Value);
        }

        [Fact]
        public async Task GetPaymentCollectionById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetPaymentCollectionById(testId)).ReturnsAsync((PaymentCollection)null);

            // Act
            var result = await _controller.GetPaymentCollectionById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_PaymentCollection_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testPaymentCollection = new PaymentCollection();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreatePaymentCollection(It.IsAny<PaymentCollection>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testPaymentCollection);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_PaymentCollection_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdatePaymentCollection_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testPaymentCollection = new PaymentCollection();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdatePaymentCollection(It.IsAny<PaymentCollection>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdatePaymentCollection(testPaymentCollection);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdatePaymentCollection_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testPaymentCollection = new PaymentCollection();
            _mockRepo.Setup(repo => repo.UpdatePaymentCollection(It.IsAny<PaymentCollection>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdatePaymentCollection(testPaymentCollection);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SavePaymentCollectionForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testPaymentCollection = new PaymentCollection();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SavePaymentCollectionForm(It.IsAny<PaymentCollection>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SavePaymentCollectionForm(testPaymentCollection);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SavePaymentCollectionForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SavePaymentCollectionForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SavePaymentCollectionForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testPaymentCollection = new PaymentCollection();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SavePaymentCollectionForm(It.IsAny<PaymentCollection>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SavePaymentCollectionForm(testPaymentCollection);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
