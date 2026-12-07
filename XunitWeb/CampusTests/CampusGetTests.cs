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
    public class CampusControllerTests
    {
        private readonly Mock<ICampus> _mockRepo;
        private readonly Mock<CampusRule> _mockRule;
        private readonly CampusController _controller;

        public CampusControllerTests()
        {
            _mockRepo = new Mock<ICampus>();
            _mockRule = new Mock<CampusRule>();
            _controller = new CampusController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_Campus_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<Campus> { new Campus() };
            _mockRepo.Setup(repo => repo.GetAllCampus()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllCampus(), Times.Once);
        }

        [Fact]
        public async Task GetAll_Campus_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllCampus()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetCampusById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedCampus = new Campus { ID = testId };
            _mockRepo.Setup(repo => repo.GetCampusById(testId)).ReturnsAsync(expectedCampus);

            // Act
            var result = await _controller.GetCampusById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedCampus, okResult.Value);
        }

        [Fact]
        public async Task GetCampusById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetCampusById(testId)).ReturnsAsync((Campus)null);

            // Act
            var result = await _controller.GetCampusById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_Campus_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newCampus = new Campus();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateCampus(newCampus)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newCampus);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_Campus_NullData_ReturnsBadRequest()
        {
            // Arrange
            Campus nullCampus = null;

            // Act
            var result = await _controller.Create(nullCampus);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("Campus data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveCampusForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var campus = new Campus();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveCampusForm(campus)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveCampusForm(campus);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveCampusForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            Campus nullCampus = null;

            // Act
            var result = await _controller.SaveCampusForm(nullCampus);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveCampusForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var campus = new Campus();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveCampusForm(campus)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveCampusForm(campus);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
