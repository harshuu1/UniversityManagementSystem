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
    public class PlacementDrivePostTests
    {
        private readonly Mock<IPlacementDrive> _mockRepo;
        private readonly Mock<PlacementDriveRule> _mockRule;
        private readonly PlacementDriveController _controller;

        public PlacementDrivePostTests()
        {
            _mockRepo = new Mock<IPlacementDrive>();
            _mockRule = new Mock<PlacementDriveRule>();
            _controller = new PlacementDriveController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_PlacementDrive_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<PlacementDrive> { new PlacementDrive() };
            _mockRepo.Setup(repo => repo.GetAllPlacementDrive()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<PlacementDrive>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetPlacementDriveById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testPlacementDrive = new PlacementDrive();
            _mockRepo.Setup(repo => repo.GetPlacementDriveById(testId)).ReturnsAsync(testPlacementDrive);

            // Act
            var result = await _controller.GetPlacementDriveById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<PlacementDrive>(okResult.Value);
        }

        [Fact]
        public async Task GetPlacementDriveById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetPlacementDriveById(testId)).ReturnsAsync((PlacementDrive)null);

            // Act
            var result = await _controller.GetPlacementDriveById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_PlacementDrive_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testPlacementDrive = new PlacementDrive();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreatePlacementDrive(It.IsAny<PlacementDrive>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testPlacementDrive);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_PlacementDrive_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdatePlacementDrive_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testPlacementDrive = new PlacementDrive();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdatePlacementDrive(It.IsAny<PlacementDrive>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdatePlacementDrive(testPlacementDrive);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdatePlacementDrive_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testPlacementDrive = new PlacementDrive();
            _mockRepo.Setup(repo => repo.UpdatePlacementDrive(It.IsAny<PlacementDrive>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdatePlacementDrive(testPlacementDrive);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SavePlacementDriveForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testPlacementDrive = new PlacementDrive();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SavePlacementDriveForm(It.IsAny<PlacementDrive>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SavePlacementDriveForm(testPlacementDrive);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SavePlacementDriveForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SavePlacementDriveForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SavePlacementDriveForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testPlacementDrive = new PlacementDrive();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SavePlacementDriveForm(It.IsAny<PlacementDrive>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SavePlacementDriveForm(testPlacementDrive);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
