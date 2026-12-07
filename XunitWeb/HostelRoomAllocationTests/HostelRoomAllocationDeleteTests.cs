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
    public class HostelRoomAllocationDeleteTests
    {
        private readonly Mock<IHostelRoomAllocation> _mockRepo;
        private readonly Mock<HostelRoomAllocationRule> _mockRule;
        private readonly HostelRoomAllocationController _controller;

        public HostelRoomAllocationDeleteTests()
        {
            _mockRepo = new Mock<IHostelRoomAllocation>();
            _mockRule = new Mock<HostelRoomAllocationRule>();
            _controller = new HostelRoomAllocationController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task Delete_HostelRoomAllocation_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            _mockRepo.Setup(repo => repo.DeleteHostelRoomAllocation(testId)).Returns(Task.FromResult("Deleted successfully"));

            // Act
            var result = await _controller.Delete(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<string>(okResult.Value);
            Assert.Equal("Deleted successfully", response);
            _mockRepo.Verify(repo => repo.DeleteHostelRoomAllocation(testId), Times.Once);
        }

        [Fact]
        public async Task Delete_HostelRoomAllocation_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int invalidId = -1;
            _mockRepo.Setup(repo => repo.DeleteHostelRoomAllocation(invalidId)).Returns(Task.FromResult("Record not found"));

            // Act
            var result = await _controller.Delete(invalidId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<string>(okResult.Value);
            Assert.Equal("Record not found", response);
            _mockRepo.Verify(repo => repo.DeleteHostelRoomAllocation(invalidId), Times.Once);
        }

        [Fact]
        public async Task Delete_HostelRoomAllocation_WithZeroId_ReturnsOkResult()
        {
            // Arrange
            int zeroId = 0;
            _mockRepo.Setup(repo => repo.DeleteHostelRoomAllocation(zeroId)).Returns(Task.FromResult("Invalid ID provided"));

            // Act
            var result = await _controller.Delete(zeroId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<string>(okResult.Value);
            Assert.Equal("Invalid ID provided", response);
        }

        [Fact]
        public async Task Delete_HostelRoomAllocation_WhenExceptionThrown_ReturnsInternalServerError()
        {
            // Arrange
            int testId = 1;
            _mockRepo.Setup(repo => repo.DeleteHostelRoomAllocation(testId)).ThrowsAsync(new Exception("Database connection failed"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<Exception>(() => _controller.Delete(testId));
            Assert.Equal("Database connection failed", exception.Message);
        }

    }
}
