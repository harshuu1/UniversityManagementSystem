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
    public class ExamRegistrationPostTests
    {
        private readonly Mock<IExamRegistration> _mockRepo;
        private readonly Mock<ExamRegistrationRule> _mockRule;
        private readonly ExamRegistrationController _controller;

        public ExamRegistrationPostTests()
        {
            _mockRepo = new Mock<IExamRegistration>();
            _mockRule = new Mock<ExamRegistrationRule>();
            _controller = new ExamRegistrationController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_ExamRegistration_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<ExamRegistration> { new ExamRegistration() };
            _mockRepo.Setup(repo => repo.GetAllExamRegistration()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<ExamRegistration>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetExamRegistrationById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testExamRegistration = new ExamRegistration();
            _mockRepo.Setup(repo => repo.GetExamRegistrationById(testId)).ReturnsAsync(testExamRegistration);

            // Act
            var result = await _controller.GetExamRegistrationById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<ExamRegistration>(okResult.Value);
        }

        [Fact]
        public async Task GetExamRegistrationById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetExamRegistrationById(testId)).ReturnsAsync((ExamRegistration)null);

            // Act
            var result = await _controller.GetExamRegistrationById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Dynamic Parent Field Tests

        [Fact]
        public async Task GetRoomVenueByPlantId_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testData = new List<ExamRegistration> { new ExamRegistration() };
            _mockRepo.Setup(repo => repo.GetRoomVenueByPlantId(testId)).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetRoomVenueByPlantId(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<ExamRegistration>>(okResult.Value);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_ExamRegistration_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testExamRegistration = new ExamRegistration();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateExamRegistration(It.IsAny<ExamRegistration>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testExamRegistration);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_ExamRegistration_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateExamRegistration_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testExamRegistration = new ExamRegistration();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateExamRegistration(It.IsAny<ExamRegistration>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateExamRegistration(testExamRegistration);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateExamRegistration_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testExamRegistration = new ExamRegistration();
            _mockRepo.Setup(repo => repo.UpdateExamRegistration(It.IsAny<ExamRegistration>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateExamRegistration(testExamRegistration);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveExamRegistrationForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testExamRegistration = new ExamRegistration();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveExamRegistrationForm(It.IsAny<ExamRegistration>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveExamRegistrationForm(testExamRegistration);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveExamRegistrationForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveExamRegistrationForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveExamRegistrationForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testExamRegistration = new ExamRegistration();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveExamRegistrationForm(It.IsAny<ExamRegistration>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveExamRegistrationForm(testExamRegistration);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
