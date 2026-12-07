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
    public class SystemNotificationControllerTests
    {
        private readonly Mock<ISystemNotification> _mockRepo;
        private readonly Mock<SystemNotificationRule> _mockRule;
        private readonly SystemNotificationController _controller;

        public SystemNotificationControllerTests()
        {
            _mockRepo = new Mock<ISystemNotification>();
            _mockRule = new Mock<SystemNotificationRule>();
            _controller = new SystemNotificationController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_SystemNotification_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<SystemNotification> { new SystemNotification() };
            _mockRepo.Setup(repo => repo.GetAllSystemNotification()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllSystemNotification(), Times.Once);
        }

        [Fact]
        public async Task GetAll_SystemNotification_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllSystemNotification()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetSystemNotificationById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedSystemNotification = new SystemNotification { ID = testId };
            _mockRepo.Setup(repo => repo.GetSystemNotificationById(testId)).ReturnsAsync(expectedSystemNotification);

            // Act
            var result = await _controller.GetSystemNotificationById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedSystemNotification, okResult.Value);
        }

        [Fact]
        public async Task GetSystemNotificationById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetSystemNotificationById(testId)).ReturnsAsync((SystemNotification)null);

            // Act
            var result = await _controller.GetSystemNotificationById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_SystemNotification_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newSystemNotification = new SystemNotification();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateSystemNotification(newSystemNotification)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newSystemNotification);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_SystemNotification_NullData_ReturnsBadRequest()
        {
            // Arrange
            SystemNotification nullSystemNotification = null;

            // Act
            var result = await _controller.Create(nullSystemNotification);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("SystemNotification data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveSystemNotificationForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var systemnotification = new SystemNotification();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveSystemNotificationForm(systemnotification)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveSystemNotificationForm(systemnotification);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveSystemNotificationForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            SystemNotification nullSystemNotification = null;

            // Act
            var result = await _controller.SaveSystemNotificationForm(nullSystemNotification);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveSystemNotificationForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var systemnotification = new SystemNotification();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveSystemNotificationForm(systemnotification)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveSystemNotificationForm(systemnotification);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
