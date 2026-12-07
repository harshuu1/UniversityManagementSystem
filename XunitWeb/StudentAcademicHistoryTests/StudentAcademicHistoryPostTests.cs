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
    public class StudentAcademicHistoryPostTests
    {
        private readonly Mock<IStudentAcademicHistory> _mockRepo;
        private readonly Mock<StudentAcademicHistoryRule> _mockRule;
        private readonly StudentAcademicHistoryController _controller;

        public StudentAcademicHistoryPostTests()
        {
            _mockRepo = new Mock<IStudentAcademicHistory>();
            _mockRule = new Mock<StudentAcademicHistoryRule>();
            _controller = new StudentAcademicHistoryController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_StudentAcademicHistory_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<StudentAcademicHistory> { new StudentAcademicHistory() };
            _mockRepo.Setup(repo => repo.GetAllStudentAcademicHistory()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<StudentAcademicHistory>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetStudentAcademicHistoryById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testStudentAcademicHistory = new StudentAcademicHistory();
            _mockRepo.Setup(repo => repo.GetStudentAcademicHistoryById(testId)).ReturnsAsync(testStudentAcademicHistory);

            // Act
            var result = await _controller.GetStudentAcademicHistoryById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<StudentAcademicHistory>(okResult.Value);
        }

        [Fact]
        public async Task GetStudentAcademicHistoryById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetStudentAcademicHistoryById(testId)).ReturnsAsync((StudentAcademicHistory)null);

            // Act
            var result = await _controller.GetStudentAcademicHistoryById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_StudentAcademicHistory_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testStudentAcademicHistory = new StudentAcademicHistory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateStudentAcademicHistory(It.IsAny<StudentAcademicHistory>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testStudentAcademicHistory);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_StudentAcademicHistory_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateStudentAcademicHistory_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testStudentAcademicHistory = new StudentAcademicHistory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateStudentAcademicHistory(It.IsAny<StudentAcademicHistory>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateStudentAcademicHistory(testStudentAcademicHistory);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateStudentAcademicHistory_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testStudentAcademicHistory = new StudentAcademicHistory();
            _mockRepo.Setup(repo => repo.UpdateStudentAcademicHistory(It.IsAny<StudentAcademicHistory>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateStudentAcademicHistory(testStudentAcademicHistory);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveStudentAcademicHistoryForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testStudentAcademicHistory = new StudentAcademicHistory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveStudentAcademicHistoryForm(It.IsAny<StudentAcademicHistory>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveStudentAcademicHistoryForm(testStudentAcademicHistory);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveStudentAcademicHistoryForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveStudentAcademicHistoryForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveStudentAcademicHistoryForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testStudentAcademicHistory = new StudentAcademicHistory();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveStudentAcademicHistoryForm(It.IsAny<StudentAcademicHistory>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveStudentAcademicHistoryForm(testStudentAcademicHistory);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
