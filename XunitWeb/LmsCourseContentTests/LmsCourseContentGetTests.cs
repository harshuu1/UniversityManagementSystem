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
    public class LmsCourseContentControllerTests
    {
        private readonly Mock<ILmsCourseContent> _mockRepo;
        private readonly Mock<LmsCourseContentRule> _mockRule;
        private readonly LmsCourseContentController _controller;

        public LmsCourseContentControllerTests()
        {
            _mockRepo = new Mock<ILmsCourseContent>();
            _mockRule = new Mock<LmsCourseContentRule>();
            _controller = new LmsCourseContentController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_LmsCourseContent_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<LmsCourseContent> { new LmsCourseContent() };
            _mockRepo.Setup(repo => repo.GetAllLmsCourseContent()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllLmsCourseContent(), Times.Once);
        }

        [Fact]
        public async Task GetAll_LmsCourseContent_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllLmsCourseContent()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetLmsCourseContentById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedLmsCourseContent = new LmsCourseContent { ID = testId };
            _mockRepo.Setup(repo => repo.GetLmsCourseContentById(testId)).ReturnsAsync(expectedLmsCourseContent);

            // Act
            var result = await _controller.GetLmsCourseContentById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedLmsCourseContent, okResult.Value);
        }

        [Fact]
        public async Task GetLmsCourseContentById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetLmsCourseContentById(testId)).ReturnsAsync((LmsCourseContent)null);

            // Act
            var result = await _controller.GetLmsCourseContentById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_LmsCourseContent_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newLmsCourseContent = new LmsCourseContent();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateLmsCourseContent(newLmsCourseContent)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newLmsCourseContent);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_LmsCourseContent_NullData_ReturnsBadRequest()
        {
            // Arrange
            LmsCourseContent nullLmsCourseContent = null;

            // Act
            var result = await _controller.Create(nullLmsCourseContent);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("LmsCourseContent data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveLmsCourseContentForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var lmscoursecontent = new LmsCourseContent();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveLmsCourseContentForm(lmscoursecontent)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveLmsCourseContentForm(lmscoursecontent);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveLmsCourseContentForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            LmsCourseContent nullLmsCourseContent = null;

            // Act
            var result = await _controller.SaveLmsCourseContentForm(nullLmsCourseContent);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveLmsCourseContentForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var lmscoursecontent = new LmsCourseContent();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveLmsCourseContentForm(lmscoursecontent)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveLmsCourseContentForm(lmscoursecontent);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
