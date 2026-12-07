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
    public class ExamRegistrationControllerTests
    {
        private readonly Mock<IExamRegistration> _mockRepo;
        private readonly Mock<ExamRegistrationRule> _mockRule;
        private readonly ExamRegistrationController _controller;

        public ExamRegistrationControllerTests()
        {
            _mockRepo = new Mock<IExamRegistration>();
            _mockRule = new Mock<ExamRegistrationRule>();
            _controller = new ExamRegistrationController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_ExamRegistration_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<ExamRegistration> { new ExamRegistration() };
            _mockRepo.Setup(repo => repo.GetAllExamRegistration()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllExamRegistration(), Times.Once);
        }

        [Fact]
        public async Task GetAll_ExamRegistration_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllExamRegistration()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetExamRegistrationById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedExamRegistration = new ExamRegistration { ID = testId };
            _mockRepo.Setup(repo => repo.GetExamRegistrationById(testId)).ReturnsAsync(expectedExamRegistration);

            // Act
            var result = await _controller.GetExamRegistrationById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedExamRegistration, okResult.Value);
        }

        [Fact]
        public async Task GetExamRegistrationById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetExamRegistrationById(testId)).ReturnsAsync((ExamRegistration)null);

            // Act
            var result = await _controller.GetExamRegistrationById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetRoomVenueByPlantId_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedData = new List<RoomVenue> { new RoomVenue() };
            _mockRepo.Setup(repo => repo.GetRoomVenueByPlantId(testId)).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetRoomVenueByPlantId(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
        }

        [Fact]
        public async Task Create_ExamRegistration_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newExamRegistration = new ExamRegistration();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateExamRegistration(newExamRegistration)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newExamRegistration);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_ExamRegistration_NullData_ReturnsBadRequest()
        {
            // Arrange
            ExamRegistration nullExamRegistration = null;

            // Act
            var result = await _controller.Create(nullExamRegistration);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("ExamRegistration data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveExamRegistrationForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var examregistration = new ExamRegistration();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveExamRegistrationForm(examregistration)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveExamRegistrationForm(examregistration);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveExamRegistrationForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            ExamRegistration nullExamRegistration = null;

            // Act
            var result = await _controller.SaveExamRegistrationForm(nullExamRegistration);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveExamRegistrationForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var examregistration = new ExamRegistration();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveExamRegistrationForm(examregistration)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveExamRegistrationForm(examregistration);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
