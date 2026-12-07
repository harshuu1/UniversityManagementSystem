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
    public class ExamResultRecordControllerTests
    {
        private readonly Mock<IExamResultRecord> _mockRepo;
        private readonly Mock<ExamResultRecordRule> _mockRule;
        private readonly ExamResultRecordController _controller;

        public ExamResultRecordControllerTests()
        {
            _mockRepo = new Mock<IExamResultRecord>();
            _mockRule = new Mock<ExamResultRecordRule>();
            _controller = new ExamResultRecordController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_ExamResultRecord_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<ExamResultRecord> { new ExamResultRecord() };
            _mockRepo.Setup(repo => repo.GetAllExamResultRecord()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllExamResultRecord(), Times.Once);
        }

        [Fact]
        public async Task GetAll_ExamResultRecord_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllExamResultRecord()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetExamResultRecordById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedExamResultRecord = new ExamResultRecord { ID = testId };
            _mockRepo.Setup(repo => repo.GetExamResultRecordById(testId)).ReturnsAsync(expectedExamResultRecord);

            // Act
            var result = await _controller.GetExamResultRecordById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedExamResultRecord, okResult.Value);
        }

        [Fact]
        public async Task GetExamResultRecordById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetExamResultRecordById(testId)).ReturnsAsync((ExamResultRecord)null);

            // Act
            var result = await _controller.GetExamResultRecordById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_ExamResultRecord_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newExamResultRecord = new ExamResultRecord();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateExamResultRecord(newExamResultRecord)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newExamResultRecord);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_ExamResultRecord_NullData_ReturnsBadRequest()
        {
            // Arrange
            ExamResultRecord nullExamResultRecord = null;

            // Act
            var result = await _controller.Create(nullExamResultRecord);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("ExamResultRecord data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveExamResultRecordForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var examresultrecord = new ExamResultRecord();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveExamResultRecordForm(examresultrecord)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveExamResultRecordForm(examresultrecord);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveExamResultRecordForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            ExamResultRecord nullExamResultRecord = null;

            // Act
            var result = await _controller.SaveExamResultRecordForm(nullExamResultRecord);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveExamResultRecordForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var examresultrecord = new ExamResultRecord();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveExamResultRecordForm(examresultrecord)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveExamResultRecordForm(examresultrecord);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
