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
    public class IqacEvidenceControllerTests
    {
        private readonly Mock<IIqacEvidence> _mockRepo;
        private readonly Mock<IqacEvidenceRule> _mockRule;
        private readonly IqacEvidenceController _controller;

        public IqacEvidenceControllerTests()
        {
            _mockRepo = new Mock<IIqacEvidence>();
            _mockRule = new Mock<IqacEvidenceRule>();
            _controller = new IqacEvidenceController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_IqacEvidence_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<IqacEvidence> { new IqacEvidence() };
            _mockRepo.Setup(repo => repo.GetAllIqacEvidence()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllIqacEvidence(), Times.Once);
        }

        [Fact]
        public async Task GetAll_IqacEvidence_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllIqacEvidence()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetIqacEvidenceById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedIqacEvidence = new IqacEvidence { ID = testId };
            _mockRepo.Setup(repo => repo.GetIqacEvidenceById(testId)).ReturnsAsync(expectedIqacEvidence);

            // Act
            var result = await _controller.GetIqacEvidenceById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedIqacEvidence, okResult.Value);
        }

        [Fact]
        public async Task GetIqacEvidenceById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetIqacEvidenceById(testId)).ReturnsAsync((IqacEvidence)null);

            // Act
            var result = await _controller.GetIqacEvidenceById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetDepartmentByPlantId_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedData = new List<Department> { new Department() };
            _mockRepo.Setup(repo => repo.GetDepartmentByPlantId(testId)).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetDepartmentByPlantId(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
        }

        [Fact]
        public async Task Create_IqacEvidence_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newIqacEvidence = new IqacEvidence();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateIqacEvidence(newIqacEvidence)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newIqacEvidence);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_IqacEvidence_NullData_ReturnsBadRequest()
        {
            // Arrange
            IqacEvidence nullIqacEvidence = null;

            // Act
            var result = await _controller.Create(nullIqacEvidence);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("IqacEvidence data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveIqacEvidenceForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var iqacevidence = new IqacEvidence();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveIqacEvidenceForm(iqacevidence)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveIqacEvidenceForm(iqacevidence);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveIqacEvidenceForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            IqacEvidence nullIqacEvidence = null;

            // Act
            var result = await _controller.SaveIqacEvidenceForm(nullIqacEvidence);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveIqacEvidenceForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var iqacevidence = new IqacEvidence();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveIqacEvidenceForm(iqacevidence)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveIqacEvidenceForm(iqacevidence);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
