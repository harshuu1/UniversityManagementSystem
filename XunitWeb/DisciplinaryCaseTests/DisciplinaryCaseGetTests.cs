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
    public class DisciplinaryCaseControllerTests
    {
        private readonly Mock<IDisciplinaryCase> _mockRepo;
        private readonly Mock<DisciplinaryCaseRule> _mockRule;
        private readonly DisciplinaryCaseController _controller;

        public DisciplinaryCaseControllerTests()
        {
            _mockRepo = new Mock<IDisciplinaryCase>();
            _mockRule = new Mock<DisciplinaryCaseRule>();
            _controller = new DisciplinaryCaseController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_DisciplinaryCase_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<DisciplinaryCase> { new DisciplinaryCase() };
            _mockRepo.Setup(repo => repo.GetAllDisciplinaryCase()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllDisciplinaryCase(), Times.Once);
        }

        [Fact]
        public async Task GetAll_DisciplinaryCase_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllDisciplinaryCase()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetDisciplinaryCaseById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedDisciplinaryCase = new DisciplinaryCase { ID = testId };
            _mockRepo.Setup(repo => repo.GetDisciplinaryCaseById(testId)).ReturnsAsync(expectedDisciplinaryCase);

            // Act
            var result = await _controller.GetDisciplinaryCaseById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedDisciplinaryCase, okResult.Value);
        }

        [Fact]
        public async Task GetDisciplinaryCaseById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetDisciplinaryCaseById(testId)).ReturnsAsync((DisciplinaryCase)null);

            // Act
            var result = await _controller.GetDisciplinaryCaseById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_DisciplinaryCase_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newDisciplinaryCase = new DisciplinaryCase();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateDisciplinaryCase(newDisciplinaryCase)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newDisciplinaryCase);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_DisciplinaryCase_NullData_ReturnsBadRequest()
        {
            // Arrange
            DisciplinaryCase nullDisciplinaryCase = null;

            // Act
            var result = await _controller.Create(nullDisciplinaryCase);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("DisciplinaryCase data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveDisciplinaryCaseForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var disciplinarycase = new DisciplinaryCase();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveDisciplinaryCaseForm(disciplinarycase)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveDisciplinaryCaseForm(disciplinarycase);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveDisciplinaryCaseForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            DisciplinaryCase nullDisciplinaryCase = null;

            // Act
            var result = await _controller.SaveDisciplinaryCaseForm(nullDisciplinaryCase);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveDisciplinaryCaseForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var disciplinarycase = new DisciplinaryCase();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveDisciplinaryCaseForm(disciplinarycase)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveDisciplinaryCaseForm(disciplinarycase);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
