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
    public class AcademicSessionControllerTests
    {
        private readonly Mock<IAcademicSession> _mockRepo;
        private readonly Mock<AcademicSessionRule> _mockRule;
        private readonly AcademicSessionController _controller;

        public AcademicSessionControllerTests()
        {
            _mockRepo = new Mock<IAcademicSession>();
            _mockRule = new Mock<AcademicSessionRule>();
            _controller = new AcademicSessionController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_AcademicSession_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<AcademicSession> { new AcademicSession() };
            _mockRepo.Setup(repo => repo.GetAllAcademicSession()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllAcademicSession(), Times.Once);
        }

        [Fact]
        public async Task GetAll_AcademicSession_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllAcademicSession()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetAcademicSessionById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedAcademicSession = new AcademicSession { ID = testId };
            _mockRepo.Setup(repo => repo.GetAcademicSessionById(testId)).ReturnsAsync(expectedAcademicSession);

            // Act
            var result = await _controller.GetAcademicSessionById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedAcademicSession, okResult.Value);
        }

        [Fact]
        public async Task GetAcademicSessionById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetAcademicSessionById(testId)).ReturnsAsync((AcademicSession)null);

            // Act
            var result = await _controller.GetAcademicSessionById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_AcademicSession_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newAcademicSession = new AcademicSession();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateAcademicSession(newAcademicSession)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newAcademicSession);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_AcademicSession_NullData_ReturnsBadRequest()
        {
            // Arrange
            AcademicSession nullAcademicSession = null;

            // Act
            var result = await _controller.Create(nullAcademicSession);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("AcademicSession data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveAcademicSessionForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var academicsession = new AcademicSession();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveAcademicSessionForm(academicsession)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveAcademicSessionForm(academicsession);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveAcademicSessionForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            AcademicSession nullAcademicSession = null;

            // Act
            var result = await _controller.SaveAcademicSessionForm(nullAcademicSession);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveAcademicSessionForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var academicsession = new AcademicSession();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveAcademicSessionForm(academicsession)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveAcademicSessionForm(academicsession);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
