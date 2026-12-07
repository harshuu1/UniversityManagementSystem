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
    public class IqacCriterionControllerTests
    {
        private readonly Mock<IIqacCriterion> _mockRepo;
        private readonly Mock<IqacCriterionRule> _mockRule;
        private readonly IqacCriterionController _controller;

        public IqacCriterionControllerTests()
        {
            _mockRepo = new Mock<IIqacCriterion>();
            _mockRule = new Mock<IqacCriterionRule>();
            _controller = new IqacCriterionController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_IqacCriterion_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<IqacCriterion> { new IqacCriterion() };
            _mockRepo.Setup(repo => repo.GetAllIqacCriterion()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllIqacCriterion(), Times.Once);
        }

        [Fact]
        public async Task GetAll_IqacCriterion_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllIqacCriterion()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetIqacCriterionById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedIqacCriterion = new IqacCriterion { ID = testId };
            _mockRepo.Setup(repo => repo.GetIqacCriterionById(testId)).ReturnsAsync(expectedIqacCriterion);

            // Act
            var result = await _controller.GetIqacCriterionById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedIqacCriterion, okResult.Value);
        }

        [Fact]
        public async Task GetIqacCriterionById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetIqacCriterionById(testId)).ReturnsAsync((IqacCriterion)null);

            // Act
            var result = await _controller.GetIqacCriterionById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_IqacCriterion_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newIqacCriterion = new IqacCriterion();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateIqacCriterion(newIqacCriterion)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newIqacCriterion);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_IqacCriterion_NullData_ReturnsBadRequest()
        {
            // Arrange
            IqacCriterion nullIqacCriterion = null;

            // Act
            var result = await _controller.Create(nullIqacCriterion);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("IqacCriterion data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveIqacCriterionForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var iqaccriterion = new IqacCriterion();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveIqacCriterionForm(iqaccriterion)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveIqacCriterionForm(iqaccriterion);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveIqacCriterionForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            IqacCriterion nullIqacCriterion = null;

            // Act
            var result = await _controller.SaveIqacCriterionForm(nullIqacCriterion);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveIqacCriterionForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var iqaccriterion = new IqacCriterion();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveIqacCriterionForm(iqaccriterion)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveIqacCriterionForm(iqaccriterion);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
