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
    public class CollegeControllerTests
    {
        private readonly Mock<ICollege> _mockRepo;
        private readonly Mock<CollegeRule> _mockRule;
        private readonly CollegeController _controller;

        public CollegeControllerTests()
        {
            _mockRepo = new Mock<ICollege>();
            _mockRule = new Mock<CollegeRule>();
            _controller = new CollegeController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_College_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<College> { new College() };
            _mockRepo.Setup(repo => repo.GetAllCollege()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllCollege(), Times.Once);
        }

        [Fact]
        public async Task GetAll_College_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllCollege()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetCollegeById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedCollege = new College { ID = testId };
            _mockRepo.Setup(repo => repo.GetCollegeById(testId)).ReturnsAsync(expectedCollege);

            // Act
            var result = await _controller.GetCollegeById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedCollege, okResult.Value);
        }

        [Fact]
        public async Task GetCollegeById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetCollegeById(testId)).ReturnsAsync((College)null);

            // Act
            var result = await _controller.GetCollegeById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetCampusByUniversityId_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedData = new List<Campus> { new Campus() };
            _mockRepo.Setup(repo => repo.GetCampusByUniversityId(testId)).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetCampusByUniversityId(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
        }

        [Fact]
        public async Task Create_College_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newCollege = new College();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateCollege(newCollege)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newCollege);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_College_NullData_ReturnsBadRequest()
        {
            // Arrange
            College nullCollege = null;

            // Act
            var result = await _controller.Create(nullCollege);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("College data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveCollegeForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var college = new College();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveCollegeForm(college)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveCollegeForm(college);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveCollegeForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            College nullCollege = null;

            // Act
            var result = await _controller.SaveCollegeForm(nullCollege);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveCollegeForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var college = new College();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveCollegeForm(college)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveCollegeForm(college);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
