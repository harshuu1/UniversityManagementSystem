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
    public class IqacEvidencePostTests
    {
        private readonly Mock<IIqacEvidence> _mockRepo;
        private readonly Mock<IqacEvidenceRule> _mockRule;
        private readonly IqacEvidenceController _controller;

        public IqacEvidencePostTests()
        {
            _mockRepo = new Mock<IIqacEvidence>();
            _mockRule = new Mock<IqacEvidenceRule>();
            _controller = new IqacEvidenceController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_IqacEvidence_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<IqacEvidence> { new IqacEvidence() };
            _mockRepo.Setup(repo => repo.GetAllIqacEvidence()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<IqacEvidence>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetIqacEvidenceById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testIqacEvidence = new IqacEvidence();
            _mockRepo.Setup(repo => repo.GetIqacEvidenceById(testId)).ReturnsAsync(testIqacEvidence);

            // Act
            var result = await _controller.GetIqacEvidenceById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<IqacEvidence>(okResult.Value);
        }

        [Fact]
        public async Task GetIqacEvidenceById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetIqacEvidenceById(testId)).ReturnsAsync((IqacEvidence)null);

            // Act
            var result = await _controller.GetIqacEvidenceById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Dynamic Parent Field Tests

        [Fact]
        public async Task GetDepartmentByPlantId_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testData = new List<IqacEvidence> { new IqacEvidence() };
            _mockRepo.Setup(repo => repo.GetDepartmentByPlantId(testId)).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetDepartmentByPlantId(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<IqacEvidence>>(okResult.Value);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_IqacEvidence_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testIqacEvidence = new IqacEvidence();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateIqacEvidence(It.IsAny<IqacEvidence>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testIqacEvidence);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_IqacEvidence_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateIqacEvidence_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testIqacEvidence = new IqacEvidence();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateIqacEvidence(It.IsAny<IqacEvidence>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateIqacEvidence(testIqacEvidence);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateIqacEvidence_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testIqacEvidence = new IqacEvidence();
            _mockRepo.Setup(repo => repo.UpdateIqacEvidence(It.IsAny<IqacEvidence>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateIqacEvidence(testIqacEvidence);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveIqacEvidenceForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testIqacEvidence = new IqacEvidence();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveIqacEvidenceForm(It.IsAny<IqacEvidence>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveIqacEvidenceForm(testIqacEvidence);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveIqacEvidenceForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveIqacEvidenceForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveIqacEvidenceForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testIqacEvidence = new IqacEvidence();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveIqacEvidenceForm(It.IsAny<IqacEvidence>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveIqacEvidenceForm(testIqacEvidence);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
