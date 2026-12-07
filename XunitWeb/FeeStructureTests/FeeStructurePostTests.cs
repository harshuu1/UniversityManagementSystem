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
    public class FeeStructurePostTests
    {
        private readonly Mock<IFeeStructure> _mockRepo;
        private readonly Mock<FeeStructureRule> _mockRule;
        private readonly FeeStructureController _controller;

        public FeeStructurePostTests()
        {
            _mockRepo = new Mock<IFeeStructure>();
            _mockRule = new Mock<FeeStructureRule>();
            _controller = new FeeStructureController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_FeeStructure_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<FeeStructure> { new FeeStructure() };
            _mockRepo.Setup(repo => repo.GetAllFeeStructure()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<FeeStructure>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetFeeStructureById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testFeeStructure = new FeeStructure();
            _mockRepo.Setup(repo => repo.GetFeeStructureById(testId)).ReturnsAsync(testFeeStructure);

            // Act
            var result = await _controller.GetFeeStructureById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<FeeStructure>(okResult.Value);
        }

        [Fact]
        public async Task GetFeeStructureById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetFeeStructureById(testId)).ReturnsAsync((FeeStructure)null);

            // Act
            var result = await _controller.GetFeeStructureById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_FeeStructure_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testFeeStructure = new FeeStructure();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateFeeStructure(It.IsAny<FeeStructure>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testFeeStructure);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_FeeStructure_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateFeeStructure_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testFeeStructure = new FeeStructure();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateFeeStructure(It.IsAny<FeeStructure>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateFeeStructure(testFeeStructure);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateFeeStructure_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testFeeStructure = new FeeStructure();
            _mockRepo.Setup(repo => repo.UpdateFeeStructure(It.IsAny<FeeStructure>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateFeeStructure(testFeeStructure);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveFeeStructureForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testFeeStructure = new FeeStructure();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveFeeStructureForm(It.IsAny<FeeStructure>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveFeeStructureForm(testFeeStructure);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveFeeStructureForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveFeeStructureForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveFeeStructureForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testFeeStructure = new FeeStructure();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveFeeStructureForm(It.IsAny<FeeStructure>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveFeeStructureForm(testFeeStructure);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
