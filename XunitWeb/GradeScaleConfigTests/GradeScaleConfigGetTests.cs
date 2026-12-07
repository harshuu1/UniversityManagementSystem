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
    public class GradeScaleConfigControllerTests
    {
        private readonly Mock<IGradeScaleConfig> _mockRepo;
        private readonly Mock<GradeScaleConfigRule> _mockRule;
        private readonly GradeScaleConfigController _controller;

        public GradeScaleConfigControllerTests()
        {
            _mockRepo = new Mock<IGradeScaleConfig>();
            _mockRule = new Mock<GradeScaleConfigRule>();
            _controller = new GradeScaleConfigController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_GradeScaleConfig_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<GradeScaleConfig> { new GradeScaleConfig() };
            _mockRepo.Setup(repo => repo.GetAllGradeScaleConfig()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllGradeScaleConfig(), Times.Once);
        }

        [Fact]
        public async Task GetAll_GradeScaleConfig_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllGradeScaleConfig()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetGradeScaleConfigById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedGradeScaleConfig = new GradeScaleConfig { ID = testId };
            _mockRepo.Setup(repo => repo.GetGradeScaleConfigById(testId)).ReturnsAsync(expectedGradeScaleConfig);

            // Act
            var result = await _controller.GetGradeScaleConfigById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedGradeScaleConfig, okResult.Value);
        }

        [Fact]
        public async Task GetGradeScaleConfigById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetGradeScaleConfigById(testId)).ReturnsAsync((GradeScaleConfig)null);

            // Act
            var result = await _controller.GetGradeScaleConfigById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_GradeScaleConfig_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newGradeScaleConfig = new GradeScaleConfig();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateGradeScaleConfig(newGradeScaleConfig)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newGradeScaleConfig);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_GradeScaleConfig_NullData_ReturnsBadRequest()
        {
            // Arrange
            GradeScaleConfig nullGradeScaleConfig = null;

            // Act
            var result = await _controller.Create(nullGradeScaleConfig);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("GradeScaleConfig data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveGradeScaleConfigForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var gradescaleconfig = new GradeScaleConfig();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveGradeScaleConfigForm(gradescaleconfig)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveGradeScaleConfigForm(gradescaleconfig);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveGradeScaleConfigForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            GradeScaleConfig nullGradeScaleConfig = null;

            // Act
            var result = await _controller.SaveGradeScaleConfigForm(nullGradeScaleConfig);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveGradeScaleConfigForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var gradescaleconfig = new GradeScaleConfig();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveGradeScaleConfigForm(gradescaleconfig)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveGradeScaleConfigForm(gradescaleconfig);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
