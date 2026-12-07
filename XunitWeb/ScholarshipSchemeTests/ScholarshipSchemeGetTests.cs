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
    public class ScholarshipSchemeControllerTests
    {
        private readonly Mock<IScholarshipScheme> _mockRepo;
        private readonly Mock<ScholarshipSchemeRule> _mockRule;
        private readonly ScholarshipSchemeController _controller;

        public ScholarshipSchemeControllerTests()
        {
            _mockRepo = new Mock<IScholarshipScheme>();
            _mockRule = new Mock<ScholarshipSchemeRule>();
            _controller = new ScholarshipSchemeController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_ScholarshipScheme_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<ScholarshipScheme> { new ScholarshipScheme() };
            _mockRepo.Setup(repo => repo.GetAllScholarshipScheme()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllScholarshipScheme(), Times.Once);
        }

        [Fact]
        public async Task GetAll_ScholarshipScheme_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllScholarshipScheme()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetScholarshipSchemeById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedScholarshipScheme = new ScholarshipScheme { ID = testId };
            _mockRepo.Setup(repo => repo.GetScholarshipSchemeById(testId)).ReturnsAsync(expectedScholarshipScheme);

            // Act
            var result = await _controller.GetScholarshipSchemeById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedScholarshipScheme, okResult.Value);
        }

        [Fact]
        public async Task GetScholarshipSchemeById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetScholarshipSchemeById(testId)).ReturnsAsync((ScholarshipScheme)null);

            // Act
            var result = await _controller.GetScholarshipSchemeById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_ScholarshipScheme_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newScholarshipScheme = new ScholarshipScheme();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateScholarshipScheme(newScholarshipScheme)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newScholarshipScheme);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_ScholarshipScheme_NullData_ReturnsBadRequest()
        {
            // Arrange
            ScholarshipScheme nullScholarshipScheme = null;

            // Act
            var result = await _controller.Create(nullScholarshipScheme);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("ScholarshipScheme data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveScholarshipSchemeForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var scholarshipscheme = new ScholarshipScheme();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveScholarshipSchemeForm(scholarshipscheme)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveScholarshipSchemeForm(scholarshipscheme);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveScholarshipSchemeForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            ScholarshipScheme nullScholarshipScheme = null;

            // Act
            var result = await _controller.SaveScholarshipSchemeForm(nullScholarshipScheme);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveScholarshipSchemeForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var scholarshipscheme = new ScholarshipScheme();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveScholarshipSchemeForm(scholarshipscheme)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveScholarshipSchemeForm(scholarshipscheme);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
