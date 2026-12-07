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
    public class LmsAssignmentSubmissionControllerTests
    {
        private readonly Mock<ILmsAssignmentSubmission> _mockRepo;
        private readonly Mock<LmsAssignmentSubmissionRule> _mockRule;
        private readonly LmsAssignmentSubmissionController _controller;

        public LmsAssignmentSubmissionControllerTests()
        {
            _mockRepo = new Mock<ILmsAssignmentSubmission>();
            _mockRule = new Mock<LmsAssignmentSubmissionRule>();
            _controller = new LmsAssignmentSubmissionController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_LmsAssignmentSubmission_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<LmsAssignmentSubmission> { new LmsAssignmentSubmission() };
            _mockRepo.Setup(repo => repo.GetAllLmsAssignmentSubmission()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllLmsAssignmentSubmission(), Times.Once);
        }

        [Fact]
        public async Task GetAll_LmsAssignmentSubmission_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllLmsAssignmentSubmission()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetLmsAssignmentSubmissionById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedLmsAssignmentSubmission = new LmsAssignmentSubmission { ID = testId };
            _mockRepo.Setup(repo => repo.GetLmsAssignmentSubmissionById(testId)).ReturnsAsync(expectedLmsAssignmentSubmission);

            // Act
            var result = await _controller.GetLmsAssignmentSubmissionById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedLmsAssignmentSubmission, okResult.Value);
        }

        [Fact]
        public async Task GetLmsAssignmentSubmissionById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetLmsAssignmentSubmissionById(testId)).ReturnsAsync((LmsAssignmentSubmission)null);

            // Act
            var result = await _controller.GetLmsAssignmentSubmissionById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_LmsAssignmentSubmission_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newLmsAssignmentSubmission = new LmsAssignmentSubmission();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateLmsAssignmentSubmission(newLmsAssignmentSubmission)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newLmsAssignmentSubmission);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_LmsAssignmentSubmission_NullData_ReturnsBadRequest()
        {
            // Arrange
            LmsAssignmentSubmission nullLmsAssignmentSubmission = null;

            // Act
            var result = await _controller.Create(nullLmsAssignmentSubmission);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("LmsAssignmentSubmission data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveLmsAssignmentSubmissionForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var lmsassignmentsubmission = new LmsAssignmentSubmission();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveLmsAssignmentSubmissionForm(lmsassignmentsubmission)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveLmsAssignmentSubmissionForm(lmsassignmentsubmission);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveLmsAssignmentSubmissionForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            LmsAssignmentSubmission nullLmsAssignmentSubmission = null;

            // Act
            var result = await _controller.SaveLmsAssignmentSubmissionForm(nullLmsAssignmentSubmission);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveLmsAssignmentSubmissionForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var lmsassignmentsubmission = new LmsAssignmentSubmission();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveLmsAssignmentSubmissionForm(lmsassignmentsubmission)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveLmsAssignmentSubmissionForm(lmsassignmentsubmission);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
