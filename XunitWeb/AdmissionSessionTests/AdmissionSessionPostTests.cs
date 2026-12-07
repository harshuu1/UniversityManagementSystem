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
    public class AdmissionSessionPostTests
    {
        private readonly Mock<IAdmissionSession> _mockRepo;
        private readonly Mock<AdmissionSessionRule> _mockRule;
        private readonly AdmissionSessionController _controller;

        public AdmissionSessionPostTests()
        {
            _mockRepo = new Mock<IAdmissionSession>();
            _mockRule = new Mock<AdmissionSessionRule>();
            _controller = new AdmissionSessionController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_AdmissionSession_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<AdmissionSession> { new AdmissionSession() };
            _mockRepo.Setup(repo => repo.GetAllAdmissionSession()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<AdmissionSession>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetAdmissionSessionById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testAdmissionSession = new AdmissionSession();
            _mockRepo.Setup(repo => repo.GetAdmissionSessionById(testId)).ReturnsAsync(testAdmissionSession);

            // Act
            var result = await _controller.GetAdmissionSessionById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<AdmissionSession>(okResult.Value);
        }

        [Fact]
        public async Task GetAdmissionSessionById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetAdmissionSessionById(testId)).ReturnsAsync((AdmissionSession)null);

            // Act
            var result = await _controller.GetAdmissionSessionById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_AdmissionSession_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testAdmissionSession = new AdmissionSession();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateAdmissionSession(It.IsAny<AdmissionSession>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testAdmissionSession);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_AdmissionSession_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateAdmissionSession_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testAdmissionSession = new AdmissionSession();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateAdmissionSession(It.IsAny<AdmissionSession>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateAdmissionSession(testAdmissionSession);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateAdmissionSession_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testAdmissionSession = new AdmissionSession();
            _mockRepo.Setup(repo => repo.UpdateAdmissionSession(It.IsAny<AdmissionSession>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateAdmissionSession(testAdmissionSession);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveAdmissionSessionForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testAdmissionSession = new AdmissionSession();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveAdmissionSessionForm(It.IsAny<AdmissionSession>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveAdmissionSessionForm(testAdmissionSession);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveAdmissionSessionForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveAdmissionSessionForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveAdmissionSessionForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testAdmissionSession = new AdmissionSession();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveAdmissionSessionForm(It.IsAny<AdmissionSession>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveAdmissionSessionForm(testAdmissionSession);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
