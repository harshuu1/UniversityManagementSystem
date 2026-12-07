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
    public class ExamMarksEntryPostTests
    {
        private readonly Mock<IExamMarksEntry> _mockRepo;
        private readonly Mock<ExamMarksEntryRule> _mockRule;
        private readonly ExamMarksEntryController _controller;

        public ExamMarksEntryPostTests()
        {
            _mockRepo = new Mock<IExamMarksEntry>();
            _mockRule = new Mock<ExamMarksEntryRule>();
            _controller = new ExamMarksEntryController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_ExamMarksEntry_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<ExamMarksEntry> { new ExamMarksEntry() };
            _mockRepo.Setup(repo => repo.GetAllExamMarksEntry()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<ExamMarksEntry>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetExamMarksEntryById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testExamMarksEntry = new ExamMarksEntry();
            _mockRepo.Setup(repo => repo.GetExamMarksEntryById(testId)).ReturnsAsync(testExamMarksEntry);

            // Act
            var result = await _controller.GetExamMarksEntryById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<ExamMarksEntry>(okResult.Value);
        }

        [Fact]
        public async Task GetExamMarksEntryById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetExamMarksEntryById(testId)).ReturnsAsync((ExamMarksEntry)null);

            // Act
            var result = await _controller.GetExamMarksEntryById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_ExamMarksEntry_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testExamMarksEntry = new ExamMarksEntry();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateExamMarksEntry(It.IsAny<ExamMarksEntry>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testExamMarksEntry);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_ExamMarksEntry_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateExamMarksEntry_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testExamMarksEntry = new ExamMarksEntry();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateExamMarksEntry(It.IsAny<ExamMarksEntry>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateExamMarksEntry(testExamMarksEntry);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateExamMarksEntry_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testExamMarksEntry = new ExamMarksEntry();
            _mockRepo.Setup(repo => repo.UpdateExamMarksEntry(It.IsAny<ExamMarksEntry>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateExamMarksEntry(testExamMarksEntry);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveExamMarksEntryForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testExamMarksEntry = new ExamMarksEntry();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveExamMarksEntryForm(It.IsAny<ExamMarksEntry>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveExamMarksEntryForm(testExamMarksEntry);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveExamMarksEntryForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveExamMarksEntryForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveExamMarksEntryForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testExamMarksEntry = new ExamMarksEntry();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveExamMarksEntryForm(It.IsAny<ExamMarksEntry>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveExamMarksEntryForm(testExamMarksEntry);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
