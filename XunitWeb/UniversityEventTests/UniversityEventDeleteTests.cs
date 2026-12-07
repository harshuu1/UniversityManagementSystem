using System;
using System.Collections.Generic;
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
    public class UniversityEventDeleteTests
    {
        private readonly Mock<IUniversityEvent> _mockRepo;
        private readonly Mock<UniversityEventRule> _mockRule;
        private readonly UniversityEventController _controller;

        public UniversityEventDeleteTests()
        {
            _mockRepo = new Mock<IUniversityEvent>();
            _mockRule = new Mock<UniversityEventRule>();
            _controller = new UniversityEventController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task Delete_UniversityEvent_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            _mockRepo.Setup(repo => repo.DeleteUniversityEvent(testId)).Returns(Task.FromResult("Deleted successfully"));

            // Act
            var result = await _controller.Delete(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<string>(okResult.Value);
            Assert.Equal("Deleted successfully", response);
            _mockRepo.Verify(repo => repo.DeleteUniversityEvent(testId), Times.Once);
        }

        [Fact]
        public async Task Delete_UniversityEvent_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int invalidId = -1;
            _mockRepo.Setup(repo => repo.DeleteUniversityEvent(invalidId)).Returns(Task.FromResult("Record not found"));

            // Act
            var result = await _controller.Delete(invalidId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<string>(okResult.Value);
            Assert.Equal("Record not found", response);
            _mockRepo.Verify(repo => repo.DeleteUniversityEvent(invalidId), Times.Once);
        }

        [Fact]
        public async Task Delete_UniversityEvent_WithZeroId_ReturnsOkResult()
        {
            // Arrange
            int zeroId = 0;
            _mockRepo.Setup(repo => repo.DeleteUniversityEvent(zeroId)).Returns(Task.FromResult("Invalid ID provided"));

            // Act
            var result = await _controller.Delete(zeroId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<string>(okResult.Value);
            Assert.Equal("Invalid ID provided", response);
        }

        [Fact]
        public async Task Delete_UniversityEvent_WhenExceptionThrown_ReturnsInternalServerError()
        {
            // Arrange
            int testId = 1;
            _mockRepo.Setup(repo => repo.DeleteUniversityEvent(testId)).ThrowsAsync(new Exception("Database connection failed"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<Exception>(() => _controller.Delete(testId));
            Assert.Equal("Database connection failed", exception.Message);
        }

    }
}
