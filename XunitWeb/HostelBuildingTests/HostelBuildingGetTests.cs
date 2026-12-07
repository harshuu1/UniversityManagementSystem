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
    public class HostelBuildingControllerTests
    {
        private readonly Mock<IHostelBuilding> _mockRepo;
        private readonly Mock<HostelBuildingRule> _mockRule;
        private readonly HostelBuildingController _controller;

        public HostelBuildingControllerTests()
        {
            _mockRepo = new Mock<IHostelBuilding>();
            _mockRule = new Mock<HostelBuildingRule>();
            _controller = new HostelBuildingController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_HostelBuilding_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<HostelBuilding> { new HostelBuilding() };
            _mockRepo.Setup(repo => repo.GetAllHostelBuilding()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllHostelBuilding(), Times.Once);
        }

        [Fact]
        public async Task GetAll_HostelBuilding_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllHostelBuilding()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetHostelBuildingById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedHostelBuilding = new HostelBuilding { ID = testId };
            _mockRepo.Setup(repo => repo.GetHostelBuildingById(testId)).ReturnsAsync(expectedHostelBuilding);

            // Act
            var result = await _controller.GetHostelBuildingById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedHostelBuilding, okResult.Value);
        }

        [Fact]
        public async Task GetHostelBuildingById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetHostelBuildingById(testId)).ReturnsAsync((HostelBuilding)null);

            // Act
            var result = await _controller.GetHostelBuildingById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_HostelBuilding_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newHostelBuilding = new HostelBuilding();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateHostelBuilding(newHostelBuilding)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newHostelBuilding);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_HostelBuilding_NullData_ReturnsBadRequest()
        {
            // Arrange
            HostelBuilding nullHostelBuilding = null;

            // Act
            var result = await _controller.Create(nullHostelBuilding);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("HostelBuilding data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveHostelBuildingForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var hostelbuilding = new HostelBuilding();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveHostelBuildingForm(hostelbuilding)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveHostelBuildingForm(hostelbuilding);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveHostelBuildingForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            HostelBuilding nullHostelBuilding = null;

            // Act
            var result = await _controller.SaveHostelBuildingForm(nullHostelBuilding);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveHostelBuildingForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var hostelbuilding = new HostelBuilding();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveHostelBuildingForm(hostelbuilding)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveHostelBuildingForm(hostelbuilding);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
