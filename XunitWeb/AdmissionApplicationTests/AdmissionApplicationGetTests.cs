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
    public class AdmissionApplicationControllerTests
    {
        private readonly Mock<IAdmissionApplication> _mockRepo;
        private readonly Mock<AdmissionApplicationRule> _mockRule;
        private readonly AdmissionApplicationController _controller;

        public AdmissionApplicationControllerTests()
        {
            _mockRepo = new Mock<IAdmissionApplication>();
            _mockRule = new Mock<AdmissionApplicationRule>();
            _controller = new AdmissionApplicationController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_AdmissionApplication_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<AdmissionApplication> { new AdmissionApplication() };
            _mockRepo.Setup(repo => repo.GetAllAdmissionApplication()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllAdmissionApplication(), Times.Once);
        }

        [Fact]
        public async Task GetAll_AdmissionApplication_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllAdmissionApplication()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetAdmissionApplicationById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedAdmissionApplication = new AdmissionApplication { ID = testId };
            _mockRepo.Setup(repo => repo.GetAdmissionApplicationById(testId)).ReturnsAsync(expectedAdmissionApplication);

            // Act
            var result = await _controller.GetAdmissionApplicationById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedAdmissionApplication, okResult.Value);
        }

        [Fact]
        public async Task GetAdmissionApplicationById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetAdmissionApplicationById(testId)).ReturnsAsync((AdmissionApplication)null);

            // Act
            var result = await _controller.GetAdmissionApplicationById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetAdmissionSessionByPlantId_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedData = new List<AdmissionSession> { new AdmissionSession() };
            _mockRepo.Setup(repo => repo.GetAdmissionSessionByPlantId(testId)).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAdmissionSessionByPlantId(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
        }

        [Fact]
        public async Task Create_AdmissionApplication_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newAdmissionApplication = new AdmissionApplication();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateAdmissionApplication(newAdmissionApplication)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newAdmissionApplication);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_AdmissionApplication_NullData_ReturnsBadRequest()
        {
            // Arrange
            AdmissionApplication nullAdmissionApplication = null;

            // Act
            var result = await _controller.Create(nullAdmissionApplication);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("AdmissionApplication data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveAdmissionApplicationForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var admissionapplication = new AdmissionApplication();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveAdmissionApplicationForm(admissionapplication)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveAdmissionApplicationForm(admissionapplication);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveAdmissionApplicationForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            AdmissionApplication nullAdmissionApplication = null;

            // Act
            var result = await _controller.SaveAdmissionApplicationForm(nullAdmissionApplication);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveAdmissionApplicationForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var admissionapplication = new AdmissionApplication();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveAdmissionApplicationForm(admissionapplication)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveAdmissionApplicationForm(admissionapplication);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
