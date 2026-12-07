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
    public class GradeScaleConfigPostTests
    {
        private readonly Mock<IGradeScaleConfig> _mockRepo;
        private readonly Mock<GradeScaleConfigRule> _mockRule;
        private readonly GradeScaleConfigController _controller;

        public GradeScaleConfigPostTests()
        {
            _mockRepo = new Mock<IGradeScaleConfig>();
            _mockRule = new Mock<GradeScaleConfigRule>();
            _controller = new GradeScaleConfigController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_GradeScaleConfig_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<GradeScaleConfig> { new GradeScaleConfig() };
            _mockRepo.Setup(repo => repo.GetAllGradeScaleConfig()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<GradeScaleConfig>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetGradeScaleConfigById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testGradeScaleConfig = new GradeScaleConfig();
            _mockRepo.Setup(repo => repo.GetGradeScaleConfigById(testId)).ReturnsAsync(testGradeScaleConfig);

            // Act
            var result = await _controller.GetGradeScaleConfigById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<GradeScaleConfig>(okResult.Value);
        }

        [Fact]
        public async Task GetGradeScaleConfigById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetGradeScaleConfigById(testId)).ReturnsAsync((GradeScaleConfig)null);

            // Act
            var result = await _controller.GetGradeScaleConfigById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_GradeScaleConfig_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testGradeScaleConfig = new GradeScaleConfig();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateGradeScaleConfig(It.IsAny<GradeScaleConfig>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testGradeScaleConfig);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_GradeScaleConfig_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateGradeScaleConfig_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testGradeScaleConfig = new GradeScaleConfig();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateGradeScaleConfig(It.IsAny<GradeScaleConfig>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateGradeScaleConfig(testGradeScaleConfig);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateGradeScaleConfig_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testGradeScaleConfig = new GradeScaleConfig();
            _mockRepo.Setup(repo => repo.UpdateGradeScaleConfig(It.IsAny<GradeScaleConfig>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateGradeScaleConfig(testGradeScaleConfig);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveGradeScaleConfigForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testGradeScaleConfig = new GradeScaleConfig();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveGradeScaleConfigForm(It.IsAny<GradeScaleConfig>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveGradeScaleConfigForm(testGradeScaleConfig);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveGradeScaleConfigForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveGradeScaleConfigForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveGradeScaleConfigForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testGradeScaleConfig = new GradeScaleConfig();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveGradeScaleConfigForm(It.IsAny<GradeScaleConfig>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveGradeScaleConfigForm(testGradeScaleConfig);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
