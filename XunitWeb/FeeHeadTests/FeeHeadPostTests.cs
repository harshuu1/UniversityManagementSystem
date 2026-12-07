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
    public class FeeHeadPostTests
    {
        private readonly Mock<IFeeHead> _mockRepo;
        private readonly Mock<FeeHeadRule> _mockRule;
        private readonly FeeHeadController _controller;

        public FeeHeadPostTests()
        {
            _mockRepo = new Mock<IFeeHead>();
            _mockRule = new Mock<FeeHeadRule>();
            _controller = new FeeHeadController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_FeeHead_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<FeeHead> { new FeeHead() };
            _mockRepo.Setup(repo => repo.GetAllFeeHead()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<FeeHead>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetFeeHeadById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testFeeHead = new FeeHead();
            _mockRepo.Setup(repo => repo.GetFeeHeadById(testId)).ReturnsAsync(testFeeHead);

            // Act
            var result = await _controller.GetFeeHeadById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<FeeHead>(okResult.Value);
        }

        [Fact]
        public async Task GetFeeHeadById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetFeeHeadById(testId)).ReturnsAsync((FeeHead)null);

            // Act
            var result = await _controller.GetFeeHeadById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_FeeHead_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testFeeHead = new FeeHead();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateFeeHead(It.IsAny<FeeHead>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testFeeHead);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_FeeHead_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateFeeHead_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testFeeHead = new FeeHead();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateFeeHead(It.IsAny<FeeHead>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateFeeHead(testFeeHead);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateFeeHead_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testFeeHead = new FeeHead();
            _mockRepo.Setup(repo => repo.UpdateFeeHead(It.IsAny<FeeHead>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateFeeHead(testFeeHead);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveFeeHeadForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testFeeHead = new FeeHead();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveFeeHeadForm(It.IsAny<FeeHead>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveFeeHeadForm(testFeeHead);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveFeeHeadForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveFeeHeadForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveFeeHeadForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testFeeHead = new FeeHead();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveFeeHeadForm(It.IsAny<FeeHead>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveFeeHeadForm(testFeeHead);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
