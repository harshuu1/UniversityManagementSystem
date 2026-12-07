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
    public class UniversityControllerTests
    {
        private readonly Mock<IUniversity> _mockRepo;
        private readonly Mock<UniversityRule> _mockRule;
        private readonly UniversityController _controller;

        public UniversityControllerTests()
        {
            _mockRepo = new Mock<IUniversity>();
            _mockRule = new Mock<UniversityRule>();
            _controller = new UniversityController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_University_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<University> { new University() };
            _mockRepo.Setup(repo => repo.GetAllUniversity()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllUniversity(), Times.Once);
        }

        [Fact]
        public async Task GetAll_University_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllUniversity()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetUniversityById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedUniversity = new University { ID = testId };
            _mockRepo.Setup(repo => repo.GetUniversityById(testId)).ReturnsAsync(expectedUniversity);

            // Act
            var result = await _controller.GetUniversityById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedUniversity, okResult.Value);
        }

        [Fact]
        public async Task GetUniversityById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetUniversityById(testId)).ReturnsAsync((University)null);

            // Act
            var result = await _controller.GetUniversityById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_University_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newUniversity = new University();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateUniversity(newUniversity)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newUniversity);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_University_NullData_ReturnsBadRequest()
        {
            // Arrange
            University nullUniversity = null;

            // Act
            var result = await _controller.Create(nullUniversity);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("University data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveUniversityForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var university = new University();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveUniversityForm(university)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveUniversityForm(university);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveUniversityForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            University nullUniversity = null;

            // Act
            var result = await _controller.SaveUniversityForm(nullUniversity);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveUniversityForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var university = new University();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveUniversityForm(university)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveUniversityForm(university);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
