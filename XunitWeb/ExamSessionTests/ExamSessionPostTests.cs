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
    public class ExamSessionPostTests
    {
        private readonly Mock<IExamSession> _mockRepo;
        private readonly Mock<ExamSessionRule> _mockRule;
        private readonly ExamSessionController _controller;

        public ExamSessionPostTests()
        {
            _mockRepo = new Mock<IExamSession>();
            _mockRule = new Mock<ExamSessionRule>();
            _controller = new ExamSessionController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_ExamSession_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<ExamSession> { new ExamSession() };
            _mockRepo.Setup(repo => repo.GetAllExamSession()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<ExamSession>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetExamSessionById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testExamSession = new ExamSession();
            _mockRepo.Setup(repo => repo.GetExamSessionById(testId)).ReturnsAsync(testExamSession);

            // Act
            var result = await _controller.GetExamSessionById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<ExamSession>(okResult.Value);
        }

        [Fact]
        public async Task GetExamSessionById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetExamSessionById(testId)).ReturnsAsync((ExamSession)null);

            // Act
            var result = await _controller.GetExamSessionById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_ExamSession_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testExamSession = new ExamSession();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateExamSession(It.IsAny<ExamSession>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testExamSession);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_ExamSession_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateExamSession_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testExamSession = new ExamSession();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateExamSession(It.IsAny<ExamSession>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateExamSession(testExamSession);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateExamSession_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testExamSession = new ExamSession();
            _mockRepo.Setup(repo => repo.UpdateExamSession(It.IsAny<ExamSession>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateExamSession(testExamSession);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveExamSessionForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testExamSession = new ExamSession();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveExamSessionForm(It.IsAny<ExamSession>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveExamSessionForm(testExamSession);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveExamSessionForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveExamSessionForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveExamSessionForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testExamSession = new ExamSession();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveExamSessionForm(It.IsAny<ExamSession>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveExamSessionForm(testExamSession);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
