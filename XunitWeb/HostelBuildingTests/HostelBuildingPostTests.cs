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
    public class HostelBuildingPostTests
    {
        private readonly Mock<IHostelBuilding> _mockRepo;
        private readonly Mock<HostelBuildingRule> _mockRule;
        private readonly HostelBuildingController _controller;

        public HostelBuildingPostTests()
        {
            _mockRepo = new Mock<IHostelBuilding>();
            _mockRule = new Mock<HostelBuildingRule>();
            _controller = new HostelBuildingController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_HostelBuilding_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<HostelBuilding> { new HostelBuilding() };
            _mockRepo.Setup(repo => repo.GetAllHostelBuilding()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<HostelBuilding>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetHostelBuildingById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testHostelBuilding = new HostelBuilding();
            _mockRepo.Setup(repo => repo.GetHostelBuildingById(testId)).ReturnsAsync(testHostelBuilding);

            // Act
            var result = await _controller.GetHostelBuildingById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<HostelBuilding>(okResult.Value);
        }

        [Fact]
        public async Task GetHostelBuildingById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetHostelBuildingById(testId)).ReturnsAsync((HostelBuilding)null);

            // Act
            var result = await _controller.GetHostelBuildingById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_HostelBuilding_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testHostelBuilding = new HostelBuilding();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateHostelBuilding(It.IsAny<HostelBuilding>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testHostelBuilding);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_HostelBuilding_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateHostelBuilding_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testHostelBuilding = new HostelBuilding();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateHostelBuilding(It.IsAny<HostelBuilding>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateHostelBuilding(testHostelBuilding);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateHostelBuilding_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testHostelBuilding = new HostelBuilding();
            _mockRepo.Setup(repo => repo.UpdateHostelBuilding(It.IsAny<HostelBuilding>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateHostelBuilding(testHostelBuilding);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveHostelBuildingForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testHostelBuilding = new HostelBuilding();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveHostelBuildingForm(It.IsAny<HostelBuilding>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveHostelBuildingForm(testHostelBuilding);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveHostelBuildingForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveHostelBuildingForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveHostelBuildingForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testHostelBuilding = new HostelBuilding();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveHostelBuildingForm(It.IsAny<HostelBuilding>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveHostelBuildingForm(testHostelBuilding);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
