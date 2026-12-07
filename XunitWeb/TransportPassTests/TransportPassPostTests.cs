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
    public class TransportPassPostTests
    {
        private readonly Mock<ITransportPass> _mockRepo;
        private readonly Mock<TransportPassRule> _mockRule;
        private readonly TransportPassController _controller;

        public TransportPassPostTests()
        {
            _mockRepo = new Mock<ITransportPass>();
            _mockRule = new Mock<TransportPassRule>();
            _controller = new TransportPassController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_TransportPass_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<TransportPass> { new TransportPass() };
            _mockRepo.Setup(repo => repo.GetAllTransportPass()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<TransportPass>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetTransportPassById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testTransportPass = new TransportPass();
            _mockRepo.Setup(repo => repo.GetTransportPassById(testId)).ReturnsAsync(testTransportPass);

            // Act
            var result = await _controller.GetTransportPassById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<TransportPass>(okResult.Value);
        }

        [Fact]
        public async Task GetTransportPassById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetTransportPassById(testId)).ReturnsAsync((TransportPass)null);

            // Act
            var result = await _controller.GetTransportPassById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_TransportPass_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testTransportPass = new TransportPass();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateTransportPass(It.IsAny<TransportPass>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testTransportPass);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_TransportPass_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateTransportPass_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testTransportPass = new TransportPass();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateTransportPass(It.IsAny<TransportPass>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateTransportPass(testTransportPass);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateTransportPass_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testTransportPass = new TransportPass();
            _mockRepo.Setup(repo => repo.UpdateTransportPass(It.IsAny<TransportPass>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateTransportPass(testTransportPass);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveTransportPassForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testTransportPass = new TransportPass();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveTransportPassForm(It.IsAny<TransportPass>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveTransportPassForm(testTransportPass);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveTransportPassForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveTransportPassForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveTransportPassForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testTransportPass = new TransportPass();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveTransportPassForm(It.IsAny<TransportPass>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveTransportPassForm(testTransportPass);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
