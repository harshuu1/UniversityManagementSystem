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
    public class ExamSessionControllerTests
    {
        private readonly Mock<IExamSession> _mockRepo;
        private readonly Mock<ExamSessionRule> _mockRule;
        private readonly ExamSessionController _controller;

        public ExamSessionControllerTests()
        {
            _mockRepo = new Mock<IExamSession>();
            _mockRule = new Mock<ExamSessionRule>();
            _controller = new ExamSessionController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_ExamSession_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<ExamSession> { new ExamSession() };
            _mockRepo.Setup(repo => repo.GetAllExamSession()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllExamSession(), Times.Once);
        }

        [Fact]
        public async Task GetAll_ExamSession_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllExamSession()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetExamSessionById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedExamSession = new ExamSession { ID = testId };
            _mockRepo.Setup(repo => repo.GetExamSessionById(testId)).ReturnsAsync(expectedExamSession);

            // Act
            var result = await _controller.GetExamSessionById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedExamSession, okResult.Value);
        }

        [Fact]
        public async Task GetExamSessionById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetExamSessionById(testId)).ReturnsAsync((ExamSession)null);

            // Act
            var result = await _controller.GetExamSessionById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_ExamSession_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newExamSession = new ExamSession();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateExamSession(newExamSession)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newExamSession);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_ExamSession_NullData_ReturnsBadRequest()
        {
            // Arrange
            ExamSession nullExamSession = null;

            // Act
            var result = await _controller.Create(nullExamSession);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("ExamSession data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveExamSessionForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var examsession = new ExamSession();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveExamSessionForm(examsession)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveExamSessionForm(examsession);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveExamSessionForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            ExamSession nullExamSession = null;

            // Act
            var result = await _controller.SaveExamSessionForm(nullExamSession);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveExamSessionForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var examsession = new ExamSession();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveExamSessionForm(examsession)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveExamSessionForm(examsession);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
