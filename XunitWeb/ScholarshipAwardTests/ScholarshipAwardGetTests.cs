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
    public class ScholarshipAwardControllerTests
    {
        private readonly Mock<IScholarshipAward> _mockRepo;
        private readonly Mock<ScholarshipAwardRule> _mockRule;
        private readonly ScholarshipAwardController _controller;

        public ScholarshipAwardControllerTests()
        {
            _mockRepo = new Mock<IScholarshipAward>();
            _mockRule = new Mock<ScholarshipAwardRule>();
            _controller = new ScholarshipAwardController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_ScholarshipAward_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<ScholarshipAward> { new ScholarshipAward() };
            _mockRepo.Setup(repo => repo.GetAllScholarshipAward()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllScholarshipAward(), Times.Once);
        }

        [Fact]
        public async Task GetAll_ScholarshipAward_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllScholarshipAward()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetScholarshipAwardById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedScholarshipAward = new ScholarshipAward { ID = testId };
            _mockRepo.Setup(repo => repo.GetScholarshipAwardById(testId)).ReturnsAsync(expectedScholarshipAward);

            // Act
            var result = await _controller.GetScholarshipAwardById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedScholarshipAward, okResult.Value);
        }

        [Fact]
        public async Task GetScholarshipAwardById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetScholarshipAwardById(testId)).ReturnsAsync((ScholarshipAward)null);

            // Act
            var result = await _controller.GetScholarshipAwardById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_ScholarshipAward_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newScholarshipAward = new ScholarshipAward();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateScholarshipAward(newScholarshipAward)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newScholarshipAward);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_ScholarshipAward_NullData_ReturnsBadRequest()
        {
            // Arrange
            ScholarshipAward nullScholarshipAward = null;

            // Act
            var result = await _controller.Create(nullScholarshipAward);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("ScholarshipAward data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveScholarshipAwardForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var scholarshipaward = new ScholarshipAward();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveScholarshipAwardForm(scholarshipaward)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveScholarshipAwardForm(scholarshipaward);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveScholarshipAwardForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            ScholarshipAward nullScholarshipAward = null;

            // Act
            var result = await _controller.SaveScholarshipAwardForm(nullScholarshipAward);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveScholarshipAwardForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var scholarshipaward = new ScholarshipAward();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveScholarshipAwardForm(scholarshipaward)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveScholarshipAwardForm(scholarshipaward);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
