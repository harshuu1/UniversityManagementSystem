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
    public class SystemNotificationPostTests
    {
        private readonly Mock<ISystemNotification> _mockRepo;
        private readonly Mock<SystemNotificationRule> _mockRule;
        private readonly SystemNotificationController _controller;

        public SystemNotificationPostTests()
        {
            _mockRepo = new Mock<ISystemNotification>();
            _mockRule = new Mock<SystemNotificationRule>();
            _controller = new SystemNotificationController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_SystemNotification_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<SystemNotification> { new SystemNotification() };
            _mockRepo.Setup(repo => repo.GetAllSystemNotification()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<SystemNotification>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetSystemNotificationById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testSystemNotification = new SystemNotification();
            _mockRepo.Setup(repo => repo.GetSystemNotificationById(testId)).ReturnsAsync(testSystemNotification);

            // Act
            var result = await _controller.GetSystemNotificationById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<SystemNotification>(okResult.Value);
        }

        [Fact]
        public async Task GetSystemNotificationById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetSystemNotificationById(testId)).ReturnsAsync((SystemNotification)null);

            // Act
            var result = await _controller.GetSystemNotificationById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_SystemNotification_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testSystemNotification = new SystemNotification();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateSystemNotification(It.IsAny<SystemNotification>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testSystemNotification);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_SystemNotification_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateSystemNotification_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testSystemNotification = new SystemNotification();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateSystemNotification(It.IsAny<SystemNotification>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateSystemNotification(testSystemNotification);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateSystemNotification_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testSystemNotification = new SystemNotification();
            _mockRepo.Setup(repo => repo.UpdateSystemNotification(It.IsAny<SystemNotification>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateSystemNotification(testSystemNotification);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveSystemNotificationForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testSystemNotification = new SystemNotification();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveSystemNotificationForm(It.IsAny<SystemNotification>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveSystemNotificationForm(testSystemNotification);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveSystemNotificationForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveSystemNotificationForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveSystemNotificationForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testSystemNotification = new SystemNotification();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveSystemNotificationForm(It.IsAny<SystemNotification>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveSystemNotificationForm(testSystemNotification);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
