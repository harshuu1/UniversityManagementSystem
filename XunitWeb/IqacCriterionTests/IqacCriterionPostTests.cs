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
    public class IqacCriterionPostTests
    {
        private readonly Mock<IIqacCriterion> _mockRepo;
        private readonly Mock<IqacCriterionRule> _mockRule;
        private readonly IqacCriterionController _controller;

        public IqacCriterionPostTests()
        {
            _mockRepo = new Mock<IIqacCriterion>();
            _mockRule = new Mock<IqacCriterionRule>();
            _controller = new IqacCriterionController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_IqacCriterion_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<IqacCriterion> { new IqacCriterion() };
            _mockRepo.Setup(repo => repo.GetAllIqacCriterion()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<IqacCriterion>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetIqacCriterionById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testIqacCriterion = new IqacCriterion();
            _mockRepo.Setup(repo => repo.GetIqacCriterionById(testId)).ReturnsAsync(testIqacCriterion);

            // Act
            var result = await _controller.GetIqacCriterionById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<IqacCriterion>(okResult.Value);
        }

        [Fact]
        public async Task GetIqacCriterionById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetIqacCriterionById(testId)).ReturnsAsync((IqacCriterion)null);

            // Act
            var result = await _controller.GetIqacCriterionById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_IqacCriterion_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testIqacCriterion = new IqacCriterion();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateIqacCriterion(It.IsAny<IqacCriterion>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testIqacCriterion);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_IqacCriterion_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateIqacCriterion_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testIqacCriterion = new IqacCriterion();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateIqacCriterion(It.IsAny<IqacCriterion>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateIqacCriterion(testIqacCriterion);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateIqacCriterion_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testIqacCriterion = new IqacCriterion();
            _mockRepo.Setup(repo => repo.UpdateIqacCriterion(It.IsAny<IqacCriterion>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateIqacCriterion(testIqacCriterion);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveIqacCriterionForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testIqacCriterion = new IqacCriterion();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveIqacCriterionForm(It.IsAny<IqacCriterion>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveIqacCriterionForm(testIqacCriterion);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveIqacCriterionForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveIqacCriterionForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveIqacCriterionForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testIqacCriterion = new IqacCriterion();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveIqacCriterionForm(It.IsAny<IqacCriterion>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveIqacCriterionForm(testIqacCriterion);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
