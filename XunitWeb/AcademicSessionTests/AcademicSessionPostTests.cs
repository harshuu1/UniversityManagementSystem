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
    public class AcademicSessionPostTests
    {
        private readonly Mock<IAcademicSession> _mockRepo;
        private readonly Mock<AcademicSessionRule> _mockRule;
        private readonly AcademicSessionController _controller;

        public AcademicSessionPostTests()
        {
            _mockRepo = new Mock<IAcademicSession>();
            _mockRule = new Mock<AcademicSessionRule>();
            _controller = new AcademicSessionController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_AcademicSession_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<AcademicSession> { new AcademicSession() };
            _mockRepo.Setup(repo => repo.GetAllAcademicSession()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<AcademicSession>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetAcademicSessionById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testAcademicSession = new AcademicSession();
            _mockRepo.Setup(repo => repo.GetAcademicSessionById(testId)).ReturnsAsync(testAcademicSession);

            // Act
            var result = await _controller.GetAcademicSessionById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<AcademicSession>(okResult.Value);
        }

        [Fact]
        public async Task GetAcademicSessionById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetAcademicSessionById(testId)).ReturnsAsync((AcademicSession)null);

            // Act
            var result = await _controller.GetAcademicSessionById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_AcademicSession_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testAcademicSession = new AcademicSession();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateAcademicSession(It.IsAny<AcademicSession>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testAcademicSession);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_AcademicSession_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateAcademicSession_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testAcademicSession = new AcademicSession();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateAcademicSession(It.IsAny<AcademicSession>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateAcademicSession(testAcademicSession);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateAcademicSession_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testAcademicSession = new AcademicSession();
            _mockRepo.Setup(repo => repo.UpdateAcademicSession(It.IsAny<AcademicSession>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateAcademicSession(testAcademicSession);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveAcademicSessionForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testAcademicSession = new AcademicSession();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveAcademicSessionForm(It.IsAny<AcademicSession>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveAcademicSessionForm(testAcademicSession);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveAcademicSessionForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveAcademicSessionForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveAcademicSessionForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testAcademicSession = new AcademicSession();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveAcademicSessionForm(It.IsAny<AcademicSession>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveAcademicSessionForm(testAcademicSession);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
