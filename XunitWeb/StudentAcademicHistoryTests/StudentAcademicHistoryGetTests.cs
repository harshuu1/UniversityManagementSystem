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
    public class StudentAcademicHistoryControllerTests
    {
        private readonly Mock<IStudentAcademicHistory> _mockRepo;
        private readonly Mock<StudentAcademicHistoryRule> _mockRule;
        private readonly StudentAcademicHistoryController _controller;

        public StudentAcademicHistoryControllerTests()
        {
            _mockRepo = new Mock<IStudentAcademicHistory>();
            _mockRule = new Mock<StudentAcademicHistoryRule>();
            _controller = new StudentAcademicHistoryController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_StudentAcademicHistory_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<StudentAcademicHistory> { new StudentAcademicHistory() };
            _mockRepo.Setup(repo => repo.GetAllStudentAcademicHistory()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllStudentAcademicHistory(), Times.Once);
        }

        [Fact]
        public async Task GetAll_StudentAcademicHistory_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllStudentAcademicHistory()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetStudentAcademicHistoryById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedStudentAcademicHistory = new StudentAcademicHistory { ID = testId };
            _mockRepo.Setup(repo => repo.GetStudentAcademicHistoryById(testId)).ReturnsAsync(expectedStudentAcademicHistory);

            // Act
            var result = await _controller.GetStudentAcademicHistoryById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedStudentAcademicHistory, okResult.Value);
        }

        [Fact]
        public async Task GetStudentAcademicHistoryById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetStudentAcademicHistoryById(testId)).ReturnsAsync((StudentAcademicHistory)null);

            // Act
            var result = await _controller.GetStudentAcademicHistoryById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_StudentAcademicHistory_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newStudentAcademicHistory = new StudentAcademicHistory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateStudentAcademicHistory(newStudentAcademicHistory)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newStudentAcademicHistory);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_StudentAcademicHistory_NullData_ReturnsBadRequest()
        {
            // Arrange
            StudentAcademicHistory nullStudentAcademicHistory = null;

            // Act
            var result = await _controller.Create(nullStudentAcademicHistory);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("StudentAcademicHistory data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveStudentAcademicHistoryForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var studentacademichistory = new StudentAcademicHistory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveStudentAcademicHistoryForm(studentacademichistory)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveStudentAcademicHistoryForm(studentacademichistory);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveStudentAcademicHistoryForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            StudentAcademicHistory nullStudentAcademicHistory = null;

            // Act
            var result = await _controller.SaveStudentAcademicHistoryForm(nullStudentAcademicHistory);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveStudentAcademicHistoryForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var studentacademichistory = new StudentAcademicHistory();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveStudentAcademicHistoryForm(studentacademichistory)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveStudentAcademicHistoryForm(studentacademichistory);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
