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
    public class TransportPassControllerTests
    {
        private readonly Mock<ITransportPass> _mockRepo;
        private readonly Mock<TransportPassRule> _mockRule;
        private readonly TransportPassController _controller;

        public TransportPassControllerTests()
        {
            _mockRepo = new Mock<ITransportPass>();
            _mockRule = new Mock<TransportPassRule>();
            _controller = new TransportPassController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_TransportPass_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<TransportPass> { new TransportPass() };
            _mockRepo.Setup(repo => repo.GetAllTransportPass()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllTransportPass(), Times.Once);
        }

        [Fact]
        public async Task GetAll_TransportPass_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllTransportPass()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetTransportPassById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedTransportPass = new TransportPass { ID = testId };
            _mockRepo.Setup(repo => repo.GetTransportPassById(testId)).ReturnsAsync(expectedTransportPass);

            // Act
            var result = await _controller.GetTransportPassById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedTransportPass, okResult.Value);
        }

        [Fact]
        public async Task GetTransportPassById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetTransportPassById(testId)).ReturnsAsync((TransportPass)null);

            // Act
            var result = await _controller.GetTransportPassById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_TransportPass_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newTransportPass = new TransportPass();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateTransportPass(newTransportPass)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newTransportPass);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_TransportPass_NullData_ReturnsBadRequest()
        {
            // Arrange
            TransportPass nullTransportPass = null;

            // Act
            var result = await _controller.Create(nullTransportPass);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("TransportPass data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveTransportPassForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var transportpass = new TransportPass();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveTransportPassForm(transportpass)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveTransportPassForm(transportpass);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveTransportPassForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            TransportPass nullTransportPass = null;

            // Act
            var result = await _controller.SaveTransportPassForm(nullTransportPass);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveTransportPassForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var transportpass = new TransportPass();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveTransportPassForm(transportpass)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveTransportPassForm(transportpass);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
