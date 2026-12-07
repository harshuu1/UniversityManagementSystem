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
    public class AdmissionSessionControllerTests
    {
        private readonly Mock<IAdmissionSession> _mockRepo;
        private readonly Mock<AdmissionSessionRule> _mockRule;
        private readonly AdmissionSessionController _controller;

        public AdmissionSessionControllerTests()
        {
            _mockRepo = new Mock<IAdmissionSession>();
            _mockRule = new Mock<AdmissionSessionRule>();
            _controller = new AdmissionSessionController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_AdmissionSession_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<AdmissionSession> { new AdmissionSession() };
            _mockRepo.Setup(repo => repo.GetAllAdmissionSession()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllAdmissionSession(), Times.Once);
        }

        [Fact]
        public async Task GetAll_AdmissionSession_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllAdmissionSession()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetAdmissionSessionById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedAdmissionSession = new AdmissionSession { ID = testId };
            _mockRepo.Setup(repo => repo.GetAdmissionSessionById(testId)).ReturnsAsync(expectedAdmissionSession);

            // Act
            var result = await _controller.GetAdmissionSessionById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedAdmissionSession, okResult.Value);
        }

        [Fact]
        public async Task GetAdmissionSessionById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetAdmissionSessionById(testId)).ReturnsAsync((AdmissionSession)null);

            // Act
            var result = await _controller.GetAdmissionSessionById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_AdmissionSession_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newAdmissionSession = new AdmissionSession();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateAdmissionSession(newAdmissionSession)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newAdmissionSession);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_AdmissionSession_NullData_ReturnsBadRequest()
        {
            // Arrange
            AdmissionSession nullAdmissionSession = null;

            // Act
            var result = await _controller.Create(nullAdmissionSession);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("AdmissionSession data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveAdmissionSessionForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var admissionsession = new AdmissionSession();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveAdmissionSessionForm(admissionsession)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveAdmissionSessionForm(admissionsession);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveAdmissionSessionForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            AdmissionSession nullAdmissionSession = null;

            // Act
            var result = await _controller.SaveAdmissionSessionForm(nullAdmissionSession);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveAdmissionSessionForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var admissionsession = new AdmissionSession();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveAdmissionSessionForm(admissionsession)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveAdmissionSessionForm(admissionsession);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
