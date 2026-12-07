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
    public class TranscriptCertificatePostTests
    {
        private readonly Mock<ITranscriptCertificate> _mockRepo;
        private readonly Mock<TranscriptCertificateRule> _mockRule;
        private readonly TranscriptCertificateController _controller;

        public TranscriptCertificatePostTests()
        {
            _mockRepo = new Mock<ITranscriptCertificate>();
            _mockRule = new Mock<TranscriptCertificateRule>();
            _controller = new TranscriptCertificateController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_TranscriptCertificate_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<TranscriptCertificate> { new TranscriptCertificate() };
            _mockRepo.Setup(repo => repo.GetAllTranscriptCertificate()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<TranscriptCertificate>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetTranscriptCertificateById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testTranscriptCertificate = new TranscriptCertificate();
            _mockRepo.Setup(repo => repo.GetTranscriptCertificateById(testId)).ReturnsAsync(testTranscriptCertificate);

            // Act
            var result = await _controller.GetTranscriptCertificateById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<TranscriptCertificate>(okResult.Value);
        }

        [Fact]
        public async Task GetTranscriptCertificateById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetTranscriptCertificateById(testId)).ReturnsAsync((TranscriptCertificate)null);

            // Act
            var result = await _controller.GetTranscriptCertificateById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_TranscriptCertificate_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testTranscriptCertificate = new TranscriptCertificate();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateTranscriptCertificate(It.IsAny<TranscriptCertificate>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testTranscriptCertificate);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_TranscriptCertificate_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateTranscriptCertificate_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testTranscriptCertificate = new TranscriptCertificate();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateTranscriptCertificate(It.IsAny<TranscriptCertificate>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateTranscriptCertificate(testTranscriptCertificate);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateTranscriptCertificate_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testTranscriptCertificate = new TranscriptCertificate();
            _mockRepo.Setup(repo => repo.UpdateTranscriptCertificate(It.IsAny<TranscriptCertificate>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateTranscriptCertificate(testTranscriptCertificate);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveTranscriptCertificateForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testTranscriptCertificate = new TranscriptCertificate();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveTranscriptCertificateForm(It.IsAny<TranscriptCertificate>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveTranscriptCertificateForm(testTranscriptCertificate);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveTranscriptCertificateForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveTranscriptCertificateForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveTranscriptCertificateForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testTranscriptCertificate = new TranscriptCertificate();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveTranscriptCertificateForm(It.IsAny<TranscriptCertificate>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveTranscriptCertificateForm(testTranscriptCertificate);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
