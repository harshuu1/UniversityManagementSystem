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
    public class ExamResultRecordPostTests
    {
        private readonly Mock<IExamResultRecord> _mockRepo;
        private readonly Mock<ExamResultRecordRule> _mockRule;
        private readonly ExamResultRecordController _controller;

        public ExamResultRecordPostTests()
        {
            _mockRepo = new Mock<IExamResultRecord>();
            _mockRule = new Mock<ExamResultRecordRule>();
            _controller = new ExamResultRecordController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_ExamResultRecord_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<ExamResultRecord> { new ExamResultRecord() };
            _mockRepo.Setup(repo => repo.GetAllExamResultRecord()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<ExamResultRecord>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetExamResultRecordById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testExamResultRecord = new ExamResultRecord();
            _mockRepo.Setup(repo => repo.GetExamResultRecordById(testId)).ReturnsAsync(testExamResultRecord);

            // Act
            var result = await _controller.GetExamResultRecordById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<ExamResultRecord>(okResult.Value);
        }

        [Fact]
        public async Task GetExamResultRecordById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetExamResultRecordById(testId)).ReturnsAsync((ExamResultRecord)null);

            // Act
            var result = await _controller.GetExamResultRecordById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_ExamResultRecord_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testExamResultRecord = new ExamResultRecord();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateExamResultRecord(It.IsAny<ExamResultRecord>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testExamResultRecord);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_ExamResultRecord_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateExamResultRecord_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testExamResultRecord = new ExamResultRecord();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateExamResultRecord(It.IsAny<ExamResultRecord>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateExamResultRecord(testExamResultRecord);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateExamResultRecord_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testExamResultRecord = new ExamResultRecord();
            _mockRepo.Setup(repo => repo.UpdateExamResultRecord(It.IsAny<ExamResultRecord>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateExamResultRecord(testExamResultRecord);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveExamResultRecordForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testExamResultRecord = new ExamResultRecord();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveExamResultRecordForm(It.IsAny<ExamResultRecord>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveExamResultRecordForm(testExamResultRecord);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveExamResultRecordForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveExamResultRecordForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveExamResultRecordForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testExamResultRecord = new ExamResultRecord();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveExamResultRecordForm(It.IsAny<ExamResultRecord>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveExamResultRecordForm(testExamResultRecord);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
