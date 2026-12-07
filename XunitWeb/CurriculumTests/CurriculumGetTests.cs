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
    public class CurriculumControllerTests
    {
        private readonly Mock<ICurriculum> _mockRepo;
        private readonly Mock<CurriculumRule> _mockRule;
        private readonly CurriculumController _controller;

        public CurriculumControllerTests()
        {
            _mockRepo = new Mock<ICurriculum>();
            _mockRule = new Mock<CurriculumRule>();
            _controller = new CurriculumController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_Curriculum_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<Curriculum> { new Curriculum() };
            _mockRepo.Setup(repo => repo.GetAllCurriculum()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllCurriculum(), Times.Once);
        }

        [Fact]
        public async Task GetAll_Curriculum_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllCurriculum()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetCurriculumById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedCurriculum = new Curriculum { ID = testId };
            _mockRepo.Setup(repo => repo.GetCurriculumById(testId)).ReturnsAsync(expectedCurriculum);

            // Act
            var result = await _controller.GetCurriculumById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedCurriculum, okResult.Value);
        }

        [Fact]
        public async Task GetCurriculumById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetCurriculumById(testId)).ReturnsAsync((Curriculum)null);

            // Act
            var result = await _controller.GetCurriculumById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_Curriculum_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newCurriculum = new Curriculum();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateCurriculum(newCurriculum)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newCurriculum);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_Curriculum_NullData_ReturnsBadRequest()
        {
            // Arrange
            Curriculum nullCurriculum = null;

            // Act
            var result = await _controller.Create(nullCurriculum);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("Curriculum data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveCurriculumForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var curriculum = new Curriculum();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveCurriculumForm(curriculum)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveCurriculumForm(curriculum);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveCurriculumForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            Curriculum nullCurriculum = null;

            // Act
            var result = await _controller.SaveCurriculumForm(nullCurriculum);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveCurriculumForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var curriculum = new Curriculum();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveCurriculumForm(curriculum)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveCurriculumForm(curriculum);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
