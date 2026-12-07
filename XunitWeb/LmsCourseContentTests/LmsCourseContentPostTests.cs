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
    public class LmsCourseContentPostTests
    {
        private readonly Mock<ILmsCourseContent> _mockRepo;
        private readonly Mock<LmsCourseContentRule> _mockRule;
        private readonly LmsCourseContentController _controller;

        public LmsCourseContentPostTests()
        {
            _mockRepo = new Mock<ILmsCourseContent>();
            _mockRule = new Mock<LmsCourseContentRule>();
            _controller = new LmsCourseContentController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_LmsCourseContent_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<LmsCourseContent> { new LmsCourseContent() };
            _mockRepo.Setup(repo => repo.GetAllLmsCourseContent()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<LmsCourseContent>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetLmsCourseContentById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testLmsCourseContent = new LmsCourseContent();
            _mockRepo.Setup(repo => repo.GetLmsCourseContentById(testId)).ReturnsAsync(testLmsCourseContent);

            // Act
            var result = await _controller.GetLmsCourseContentById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<LmsCourseContent>(okResult.Value);
        }

        [Fact]
        public async Task GetLmsCourseContentById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetLmsCourseContentById(testId)).ReturnsAsync((LmsCourseContent)null);

            // Act
            var result = await _controller.GetLmsCourseContentById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_LmsCourseContent_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testLmsCourseContent = new LmsCourseContent();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateLmsCourseContent(It.IsAny<LmsCourseContent>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testLmsCourseContent);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_LmsCourseContent_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateLmsCourseContent_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testLmsCourseContent = new LmsCourseContent();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateLmsCourseContent(It.IsAny<LmsCourseContent>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateLmsCourseContent(testLmsCourseContent);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateLmsCourseContent_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testLmsCourseContent = new LmsCourseContent();
            _mockRepo.Setup(repo => repo.UpdateLmsCourseContent(It.IsAny<LmsCourseContent>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateLmsCourseContent(testLmsCourseContent);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveLmsCourseContentForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testLmsCourseContent = new LmsCourseContent();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveLmsCourseContentForm(It.IsAny<LmsCourseContent>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveLmsCourseContentForm(testLmsCourseContent);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveLmsCourseContentForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveLmsCourseContentForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveLmsCourseContentForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testLmsCourseContent = new LmsCourseContent();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveLmsCourseContentForm(It.IsAny<LmsCourseContent>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveLmsCourseContentForm(testLmsCourseContent);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
