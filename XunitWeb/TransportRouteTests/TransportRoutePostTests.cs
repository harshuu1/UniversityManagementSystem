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
    public class TransportRoutePostTests
    {
        private readonly Mock<ITransportRoute> _mockRepo;
        private readonly Mock<TransportRouteRule> _mockRule;
        private readonly TransportRouteController _controller;

        public TransportRoutePostTests()
        {
            _mockRepo = new Mock<ITransportRoute>();
            _mockRule = new Mock<TransportRouteRule>();
            _controller = new TransportRouteController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_TransportRoute_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<TransportRoute> { new TransportRoute() };
            _mockRepo.Setup(repo => repo.GetAllTransportRoute()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<TransportRoute>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetTransportRouteById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testTransportRoute = new TransportRoute();
            _mockRepo.Setup(repo => repo.GetTransportRouteById(testId)).ReturnsAsync(testTransportRoute);

            // Act
            var result = await _controller.GetTransportRouteById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<TransportRoute>(okResult.Value);
        }

        [Fact]
        public async Task GetTransportRouteById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetTransportRouteById(testId)).ReturnsAsync((TransportRoute)null);

            // Act
            var result = await _controller.GetTransportRouteById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_TransportRoute_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testTransportRoute = new TransportRoute();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateTransportRoute(It.IsAny<TransportRoute>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testTransportRoute);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_TransportRoute_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateTransportRoute_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testTransportRoute = new TransportRoute();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateTransportRoute(It.IsAny<TransportRoute>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateTransportRoute(testTransportRoute);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateTransportRoute_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testTransportRoute = new TransportRoute();
            _mockRepo.Setup(repo => repo.UpdateTransportRoute(It.IsAny<TransportRoute>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateTransportRoute(testTransportRoute);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveTransportRouteForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testTransportRoute = new TransportRoute();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveTransportRouteForm(It.IsAny<TransportRoute>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveTransportRouteForm(testTransportRoute);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveTransportRouteForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveTransportRouteForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveTransportRouteForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testTransportRoute = new TransportRoute();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveTransportRouteForm(It.IsAny<TransportRoute>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveTransportRouteForm(testTransportRoute);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
