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
    public class CurriculumPostTests
    {
        private readonly Mock<ICurriculum> _mockRepo;
        private readonly Mock<CurriculumRule> _mockRule;
        private readonly CurriculumController _controller;

        public CurriculumPostTests()
        {
            _mockRepo = new Mock<ICurriculum>();
            _mockRule = new Mock<CurriculumRule>();
            _controller = new CurriculumController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_Curriculum_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<Curriculum> { new Curriculum() };
            _mockRepo.Setup(repo => repo.GetAllCurriculum()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<Curriculum>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetCurriculumById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testCurriculum = new Curriculum();
            _mockRepo.Setup(repo => repo.GetCurriculumById(testId)).ReturnsAsync(testCurriculum);

            // Act
            var result = await _controller.GetCurriculumById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<Curriculum>(okResult.Value);
        }

        [Fact]
        public async Task GetCurriculumById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetCurriculumById(testId)).ReturnsAsync((Curriculum)null);

            // Act
            var result = await _controller.GetCurriculumById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_Curriculum_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testCurriculum = new Curriculum();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateCurriculum(It.IsAny<Curriculum>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testCurriculum);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_Curriculum_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateCurriculum_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testCurriculum = new Curriculum();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateCurriculum(It.IsAny<Curriculum>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateCurriculum(testCurriculum);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateCurriculum_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testCurriculum = new Curriculum();
            _mockRepo.Setup(repo => repo.UpdateCurriculum(It.IsAny<Curriculum>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateCurriculum(testCurriculum);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveCurriculumForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testCurriculum = new Curriculum();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveCurriculumForm(It.IsAny<Curriculum>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveCurriculumForm(testCurriculum);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveCurriculumForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveCurriculumForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveCurriculumForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testCurriculum = new Curriculum();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveCurriculumForm(It.IsAny<Curriculum>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveCurriculumForm(testCurriculum);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
