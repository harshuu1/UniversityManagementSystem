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
    public class AccreditationFrameworkControllerTests
    {
        private readonly Mock<IAccreditationFramework> _mockRepo;
        private readonly Mock<AccreditationFrameworkRule> _mockRule;
        private readonly AccreditationFrameworkController _controller;

        public AccreditationFrameworkControllerTests()
        {
            _mockRepo = new Mock<IAccreditationFramework>();
            _mockRule = new Mock<AccreditationFrameworkRule>();
            _controller = new AccreditationFrameworkController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_AccreditationFramework_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<AccreditationFramework> { new AccreditationFramework() };
            _mockRepo.Setup(repo => repo.GetAllAccreditationFramework()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllAccreditationFramework(), Times.Once);
        }

        [Fact]
        public async Task GetAll_AccreditationFramework_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllAccreditationFramework()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetAccreditationFrameworkById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedAccreditationFramework = new AccreditationFramework { ID = testId };
            _mockRepo.Setup(repo => repo.GetAccreditationFrameworkById(testId)).ReturnsAsync(expectedAccreditationFramework);

            // Act
            var result = await _controller.GetAccreditationFrameworkById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedAccreditationFramework, okResult.Value);
        }

        [Fact]
        public async Task GetAccreditationFrameworkById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetAccreditationFrameworkById(testId)).ReturnsAsync((AccreditationFramework)null);

            // Act
            var result = await _controller.GetAccreditationFrameworkById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_AccreditationFramework_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newAccreditationFramework = new AccreditationFramework();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateAccreditationFramework(newAccreditationFramework)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newAccreditationFramework);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_AccreditationFramework_NullData_ReturnsBadRequest()
        {
            // Arrange
            AccreditationFramework nullAccreditationFramework = null;

            // Act
            var result = await _controller.Create(nullAccreditationFramework);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("AccreditationFramework data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveAccreditationFrameworkForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var accreditationframework = new AccreditationFramework();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveAccreditationFrameworkForm(accreditationframework)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveAccreditationFrameworkForm(accreditationframework);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveAccreditationFrameworkForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            AccreditationFramework nullAccreditationFramework = null;

            // Act
            var result = await _controller.SaveAccreditationFrameworkForm(nullAccreditationFramework);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveAccreditationFrameworkForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var accreditationframework = new AccreditationFramework();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveAccreditationFrameworkForm(accreditationframework)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveAccreditationFrameworkForm(accreditationframework);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
