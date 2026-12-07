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
    public class FeeHeadControllerTests
    {
        private readonly Mock<IFeeHead> _mockRepo;
        private readonly Mock<FeeHeadRule> _mockRule;
        private readonly FeeHeadController _controller;

        public FeeHeadControllerTests()
        {
            _mockRepo = new Mock<IFeeHead>();
            _mockRule = new Mock<FeeHeadRule>();
            _controller = new FeeHeadController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_FeeHead_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<FeeHead> { new FeeHead() };
            _mockRepo.Setup(repo => repo.GetAllFeeHead()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllFeeHead(), Times.Once);
        }

        [Fact]
        public async Task GetAll_FeeHead_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllFeeHead()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetFeeHeadById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedFeeHead = new FeeHead { ID = testId };
            _mockRepo.Setup(repo => repo.GetFeeHeadById(testId)).ReturnsAsync(expectedFeeHead);

            // Act
            var result = await _controller.GetFeeHeadById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedFeeHead, okResult.Value);
        }

        [Fact]
        public async Task GetFeeHeadById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetFeeHeadById(testId)).ReturnsAsync((FeeHead)null);

            // Act
            var result = await _controller.GetFeeHeadById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_FeeHead_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newFeeHead = new FeeHead();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateFeeHead(newFeeHead)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newFeeHead);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_FeeHead_NullData_ReturnsBadRequest()
        {
            // Arrange
            FeeHead nullFeeHead = null;

            // Act
            var result = await _controller.Create(nullFeeHead);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("FeeHead data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveFeeHeadForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var feehead = new FeeHead();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveFeeHeadForm(feehead)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveFeeHeadForm(feehead);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveFeeHeadForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            FeeHead nullFeeHead = null;

            // Act
            var result = await _controller.SaveFeeHeadForm(nullFeeHead);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveFeeHeadForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var feehead = new FeeHead();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveFeeHeadForm(feehead)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveFeeHeadForm(feehead);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
