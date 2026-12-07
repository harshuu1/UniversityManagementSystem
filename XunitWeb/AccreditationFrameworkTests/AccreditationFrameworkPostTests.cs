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
    public class AccreditationFrameworkPostTests
    {
        private readonly Mock<IAccreditationFramework> _mockRepo;
        private readonly Mock<AccreditationFrameworkRule> _mockRule;
        private readonly AccreditationFrameworkController _controller;

        public AccreditationFrameworkPostTests()
        {
            _mockRepo = new Mock<IAccreditationFramework>();
            _mockRule = new Mock<AccreditationFrameworkRule>();
            _controller = new AccreditationFrameworkController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_AccreditationFramework_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<AccreditationFramework> { new AccreditationFramework() };
            _mockRepo.Setup(repo => repo.GetAllAccreditationFramework()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<AccreditationFramework>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetAccreditationFrameworkById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testAccreditationFramework = new AccreditationFramework();
            _mockRepo.Setup(repo => repo.GetAccreditationFrameworkById(testId)).ReturnsAsync(testAccreditationFramework);

            // Act
            var result = await _controller.GetAccreditationFrameworkById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<AccreditationFramework>(okResult.Value);
        }

        [Fact]
        public async Task GetAccreditationFrameworkById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetAccreditationFrameworkById(testId)).ReturnsAsync((AccreditationFramework)null);

            // Act
            var result = await _controller.GetAccreditationFrameworkById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_AccreditationFramework_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testAccreditationFramework = new AccreditationFramework();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateAccreditationFramework(It.IsAny<AccreditationFramework>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testAccreditationFramework);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_AccreditationFramework_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateAccreditationFramework_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testAccreditationFramework = new AccreditationFramework();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateAccreditationFramework(It.IsAny<AccreditationFramework>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateAccreditationFramework(testAccreditationFramework);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateAccreditationFramework_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testAccreditationFramework = new AccreditationFramework();
            _mockRepo.Setup(repo => repo.UpdateAccreditationFramework(It.IsAny<AccreditationFramework>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateAccreditationFramework(testAccreditationFramework);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveAccreditationFrameworkForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testAccreditationFramework = new AccreditationFramework();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveAccreditationFrameworkForm(It.IsAny<AccreditationFramework>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveAccreditationFrameworkForm(testAccreditationFramework);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveAccreditationFrameworkForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveAccreditationFrameworkForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveAccreditationFrameworkForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testAccreditationFramework = new AccreditationFramework();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveAccreditationFrameworkForm(It.IsAny<AccreditationFramework>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveAccreditationFrameworkForm(testAccreditationFramework);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
