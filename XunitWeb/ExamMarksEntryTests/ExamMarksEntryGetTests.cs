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
    public class ExamMarksEntryControllerTests
    {
        private readonly Mock<IExamMarksEntry> _mockRepo;
        private readonly Mock<ExamMarksEntryRule> _mockRule;
        private readonly ExamMarksEntryController _controller;

        public ExamMarksEntryControllerTests()
        {
            _mockRepo = new Mock<IExamMarksEntry>();
            _mockRule = new Mock<ExamMarksEntryRule>();
            _controller = new ExamMarksEntryController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_ExamMarksEntry_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<ExamMarksEntry> { new ExamMarksEntry() };
            _mockRepo.Setup(repo => repo.GetAllExamMarksEntry()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllExamMarksEntry(), Times.Once);
        }

        [Fact]
        public async Task GetAll_ExamMarksEntry_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllExamMarksEntry()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetExamMarksEntryById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedExamMarksEntry = new ExamMarksEntry { ID = testId };
            _mockRepo.Setup(repo => repo.GetExamMarksEntryById(testId)).ReturnsAsync(expectedExamMarksEntry);

            // Act
            var result = await _controller.GetExamMarksEntryById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedExamMarksEntry, okResult.Value);
        }

        [Fact]
        public async Task GetExamMarksEntryById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetExamMarksEntryById(testId)).ReturnsAsync((ExamMarksEntry)null);

            // Act
            var result = await _controller.GetExamMarksEntryById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_ExamMarksEntry_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newExamMarksEntry = new ExamMarksEntry();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateExamMarksEntry(newExamMarksEntry)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newExamMarksEntry);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_ExamMarksEntry_NullData_ReturnsBadRequest()
        {
            // Arrange
            ExamMarksEntry nullExamMarksEntry = null;

            // Act
            var result = await _controller.Create(nullExamMarksEntry);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("ExamMarksEntry data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveExamMarksEntryForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var exammarksentry = new ExamMarksEntry();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveExamMarksEntryForm(exammarksentry)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveExamMarksEntryForm(exammarksentry);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveExamMarksEntryForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            ExamMarksEntry nullExamMarksEntry = null;

            // Act
            var result = await _controller.SaveExamMarksEntryForm(nullExamMarksEntry);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveExamMarksEntryForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var exammarksentry = new ExamMarksEntry();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveExamMarksEntryForm(exammarksentry)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveExamMarksEntryForm(exammarksentry);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
