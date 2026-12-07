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
    public class TranscriptCertificateControllerTests
    {
        private readonly Mock<ITranscriptCertificate> _mockRepo;
        private readonly Mock<TranscriptCertificateRule> _mockRule;
        private readonly TranscriptCertificateController _controller;

        public TranscriptCertificateControllerTests()
        {
            _mockRepo = new Mock<ITranscriptCertificate>();
            _mockRule = new Mock<TranscriptCertificateRule>();
            _controller = new TranscriptCertificateController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_TranscriptCertificate_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<TranscriptCertificate> { new TranscriptCertificate() };
            _mockRepo.Setup(repo => repo.GetAllTranscriptCertificate()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllTranscriptCertificate(), Times.Once);
        }

        [Fact]
        public async Task GetAll_TranscriptCertificate_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllTranscriptCertificate()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetTranscriptCertificateById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedTranscriptCertificate = new TranscriptCertificate { ID = testId };
            _mockRepo.Setup(repo => repo.GetTranscriptCertificateById(testId)).ReturnsAsync(expectedTranscriptCertificate);

            // Act
            var result = await _controller.GetTranscriptCertificateById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedTranscriptCertificate, okResult.Value);
        }

        [Fact]
        public async Task GetTranscriptCertificateById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetTranscriptCertificateById(testId)).ReturnsAsync((TranscriptCertificate)null);

            // Act
            var result = await _controller.GetTranscriptCertificateById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_TranscriptCertificate_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newTranscriptCertificate = new TranscriptCertificate();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateTranscriptCertificate(newTranscriptCertificate)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newTranscriptCertificate);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_TranscriptCertificate_NullData_ReturnsBadRequest()
        {
            // Arrange
            TranscriptCertificate nullTranscriptCertificate = null;

            // Act
            var result = await _controller.Create(nullTranscriptCertificate);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("TranscriptCertificate data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveTranscriptCertificateForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var transcriptcertificate = new TranscriptCertificate();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveTranscriptCertificateForm(transcriptcertificate)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveTranscriptCertificateForm(transcriptcertificate);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveTranscriptCertificateForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            TranscriptCertificate nullTranscriptCertificate = null;

            // Act
            var result = await _controller.SaveTranscriptCertificateForm(nullTranscriptCertificate);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveTranscriptCertificateForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var transcriptcertificate = new TranscriptCertificate();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveTranscriptCertificateForm(transcriptcertificate)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveTranscriptCertificateForm(transcriptcertificate);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
