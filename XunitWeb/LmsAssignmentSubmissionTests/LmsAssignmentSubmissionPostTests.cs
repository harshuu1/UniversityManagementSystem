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
    public class LmsAssignmentSubmissionPostTests
    {
        private readonly Mock<ILmsAssignmentSubmission> _mockRepo;
        private readonly Mock<LmsAssignmentSubmissionRule> _mockRule;
        private readonly LmsAssignmentSubmissionController _controller;

        public LmsAssignmentSubmissionPostTests()
        {
            _mockRepo = new Mock<ILmsAssignmentSubmission>();
            _mockRule = new Mock<LmsAssignmentSubmissionRule>();
            _controller = new LmsAssignmentSubmissionController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_LmsAssignmentSubmission_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<LmsAssignmentSubmission> { new LmsAssignmentSubmission() };
            _mockRepo.Setup(repo => repo.GetAllLmsAssignmentSubmission()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<LmsAssignmentSubmission>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetLmsAssignmentSubmissionById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testLmsAssignmentSubmission = new LmsAssignmentSubmission();
            _mockRepo.Setup(repo => repo.GetLmsAssignmentSubmissionById(testId)).ReturnsAsync(testLmsAssignmentSubmission);

            // Act
            var result = await _controller.GetLmsAssignmentSubmissionById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<LmsAssignmentSubmission>(okResult.Value);
        }

        [Fact]
        public async Task GetLmsAssignmentSubmissionById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetLmsAssignmentSubmissionById(testId)).ReturnsAsync((LmsAssignmentSubmission)null);

            // Act
            var result = await _controller.GetLmsAssignmentSubmissionById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_LmsAssignmentSubmission_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testLmsAssignmentSubmission = new LmsAssignmentSubmission();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateLmsAssignmentSubmission(It.IsAny<LmsAssignmentSubmission>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testLmsAssignmentSubmission);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_LmsAssignmentSubmission_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateLmsAssignmentSubmission_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testLmsAssignmentSubmission = new LmsAssignmentSubmission();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateLmsAssignmentSubmission(It.IsAny<LmsAssignmentSubmission>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateLmsAssignmentSubmission(testLmsAssignmentSubmission);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateLmsAssignmentSubmission_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testLmsAssignmentSubmission = new LmsAssignmentSubmission();
            _mockRepo.Setup(repo => repo.UpdateLmsAssignmentSubmission(It.IsAny<LmsAssignmentSubmission>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateLmsAssignmentSubmission(testLmsAssignmentSubmission);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveLmsAssignmentSubmissionForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testLmsAssignmentSubmission = new LmsAssignmentSubmission();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveLmsAssignmentSubmissionForm(It.IsAny<LmsAssignmentSubmission>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveLmsAssignmentSubmissionForm(testLmsAssignmentSubmission);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveLmsAssignmentSubmissionForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveLmsAssignmentSubmissionForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveLmsAssignmentSubmissionForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testLmsAssignmentSubmission = new LmsAssignmentSubmission();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveLmsAssignmentSubmissionForm(It.IsAny<LmsAssignmentSubmission>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveLmsAssignmentSubmissionForm(testLmsAssignmentSubmission);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
