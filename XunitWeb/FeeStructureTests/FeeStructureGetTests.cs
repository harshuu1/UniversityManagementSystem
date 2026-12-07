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
    public class FeeStructureControllerTests
    {
        private readonly Mock<IFeeStructure> _mockRepo;
        private readonly Mock<FeeStructureRule> _mockRule;
        private readonly FeeStructureController _controller;

        public FeeStructureControllerTests()
        {
            _mockRepo = new Mock<IFeeStructure>();
            _mockRule = new Mock<FeeStructureRule>();
            _controller = new FeeStructureController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_FeeStructure_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<FeeStructure> { new FeeStructure() };
            _mockRepo.Setup(repo => repo.GetAllFeeStructure()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllFeeStructure(), Times.Once);
        }

        [Fact]
        public async Task GetAll_FeeStructure_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllFeeStructure()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetFeeStructureById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedFeeStructure = new FeeStructure { ID = testId };
            _mockRepo.Setup(repo => repo.GetFeeStructureById(testId)).ReturnsAsync(expectedFeeStructure);

            // Act
            var result = await _controller.GetFeeStructureById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedFeeStructure, okResult.Value);
        }

        [Fact]
        public async Task GetFeeStructureById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetFeeStructureById(testId)).ReturnsAsync((FeeStructure)null);

            // Act
            var result = await _controller.GetFeeStructureById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_FeeStructure_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newFeeStructure = new FeeStructure();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateFeeStructure(newFeeStructure)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newFeeStructure);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_FeeStructure_NullData_ReturnsBadRequest()
        {
            // Arrange
            FeeStructure nullFeeStructure = null;

            // Act
            var result = await _controller.Create(nullFeeStructure);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("FeeStructure data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveFeeStructureForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var feestructure = new FeeStructure();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveFeeStructureForm(feestructure)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveFeeStructureForm(feestructure);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveFeeStructureForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            FeeStructure nullFeeStructure = null;

            // Act
            var result = await _controller.SaveFeeStructureForm(nullFeeStructure);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveFeeStructureForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var feestructure = new FeeStructure();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveFeeStructureForm(feestructure)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveFeeStructureForm(feestructure);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
