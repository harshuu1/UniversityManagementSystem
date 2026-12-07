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
    public class CampusPostTests
    {
        private readonly Mock<ICampus> _mockRepo;
        private readonly Mock<CampusRule> _mockRule;
        private readonly CampusController _controller;

        public CampusPostTests()
        {
            _mockRepo = new Mock<ICampus>();
            _mockRule = new Mock<CampusRule>();
            _controller = new CampusController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_Campus_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<Campus> { new Campus() };
            _mockRepo.Setup(repo => repo.GetAllCampus()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<Campus>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetCampusById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testCampus = new Campus();
            _mockRepo.Setup(repo => repo.GetCampusById(testId)).ReturnsAsync(testCampus);

            // Act
            var result = await _controller.GetCampusById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<Campus>(okResult.Value);
        }

        [Fact]
        public async Task GetCampusById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetCampusById(testId)).ReturnsAsync((Campus)null);

            // Act
            var result = await _controller.GetCampusById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_Campus_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testCampus = new Campus();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateCampus(It.IsAny<Campus>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testCampus);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_Campus_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateCampus_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testCampus = new Campus();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateCampus(It.IsAny<Campus>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateCampus(testCampus);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateCampus_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testCampus = new Campus();
            _mockRepo.Setup(repo => repo.UpdateCampus(It.IsAny<Campus>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateCampus(testCampus);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveCampusForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testCampus = new Campus();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveCampusForm(It.IsAny<Campus>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveCampusForm(testCampus);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveCampusForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveCampusForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveCampusForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testCampus = new Campus();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveCampusForm(It.IsAny<Campus>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveCampusForm(testCampus);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
