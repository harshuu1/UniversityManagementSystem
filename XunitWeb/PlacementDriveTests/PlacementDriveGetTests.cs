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
    public class PlacementDriveControllerTests
    {
        private readonly Mock<IPlacementDrive> _mockRepo;
        private readonly Mock<PlacementDriveRule> _mockRule;
        private readonly PlacementDriveController _controller;

        public PlacementDriveControllerTests()
        {
            _mockRepo = new Mock<IPlacementDrive>();
            _mockRule = new Mock<PlacementDriveRule>();
            _controller = new PlacementDriveController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_PlacementDrive_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<PlacementDrive> { new PlacementDrive() };
            _mockRepo.Setup(repo => repo.GetAllPlacementDrive()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllPlacementDrive(), Times.Once);
        }

        [Fact]
        public async Task GetAll_PlacementDrive_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllPlacementDrive()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetPlacementDriveById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedPlacementDrive = new PlacementDrive { ID = testId };
            _mockRepo.Setup(repo => repo.GetPlacementDriveById(testId)).ReturnsAsync(expectedPlacementDrive);

            // Act
            var result = await _controller.GetPlacementDriveById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedPlacementDrive, okResult.Value);
        }

        [Fact]
        public async Task GetPlacementDriveById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetPlacementDriveById(testId)).ReturnsAsync((PlacementDrive)null);

            // Act
            var result = await _controller.GetPlacementDriveById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_PlacementDrive_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newPlacementDrive = new PlacementDrive();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreatePlacementDrive(newPlacementDrive)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newPlacementDrive);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_PlacementDrive_NullData_ReturnsBadRequest()
        {
            // Arrange
            PlacementDrive nullPlacementDrive = null;

            // Act
            var result = await _controller.Create(nullPlacementDrive);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("PlacementDrive data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SavePlacementDriveForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var placementdrive = new PlacementDrive();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SavePlacementDriveForm(placementdrive)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SavePlacementDriveForm(placementdrive);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SavePlacementDriveForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            PlacementDrive nullPlacementDrive = null;

            // Act
            var result = await _controller.SavePlacementDriveForm(nullPlacementDrive);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SavePlacementDriveForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var placementdrive = new PlacementDrive();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SavePlacementDriveForm(placementdrive)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SavePlacementDriveForm(placementdrive);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
