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
    public class TransportRouteControllerTests
    {
        private readonly Mock<ITransportRoute> _mockRepo;
        private readonly Mock<TransportRouteRule> _mockRule;
        private readonly TransportRouteController _controller;

        public TransportRouteControllerTests()
        {
            _mockRepo = new Mock<ITransportRoute>();
            _mockRule = new Mock<TransportRouteRule>();
            _controller = new TransportRouteController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_TransportRoute_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<TransportRoute> { new TransportRoute() };
            _mockRepo.Setup(repo => repo.GetAllTransportRoute()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllTransportRoute(), Times.Once);
        }

        [Fact]
        public async Task GetAll_TransportRoute_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllTransportRoute()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetTransportRouteById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedTransportRoute = new TransportRoute { ID = testId };
            _mockRepo.Setup(repo => repo.GetTransportRouteById(testId)).ReturnsAsync(expectedTransportRoute);

            // Act
            var result = await _controller.GetTransportRouteById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedTransportRoute, okResult.Value);
        }

        [Fact]
        public async Task GetTransportRouteById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetTransportRouteById(testId)).ReturnsAsync((TransportRoute)null);

            // Act
            var result = await _controller.GetTransportRouteById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_TransportRoute_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newTransportRoute = new TransportRoute();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateTransportRoute(newTransportRoute)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newTransportRoute);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_TransportRoute_NullData_ReturnsBadRequest()
        {
            // Arrange
            TransportRoute nullTransportRoute = null;

            // Act
            var result = await _controller.Create(nullTransportRoute);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("TransportRoute data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveTransportRouteForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var transportroute = new TransportRoute();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveTransportRouteForm(transportroute)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveTransportRouteForm(transportroute);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveTransportRouteForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            TransportRoute nullTransportRoute = null;

            // Act
            var result = await _controller.SaveTransportRouteForm(nullTransportRoute);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveTransportRouteForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var transportroute = new TransportRoute();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveTransportRouteForm(transportroute)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveTransportRouteForm(transportroute);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
