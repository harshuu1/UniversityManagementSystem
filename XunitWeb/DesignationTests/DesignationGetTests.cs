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
    public class DesignationControllerTests
    {
        private readonly Mock<IDesignation> _mockRepo;
        private readonly Mock<DesignationRule> _mockRule;
        private readonly DesignationController _controller;

        public DesignationControllerTests()
        {
            _mockRepo = new Mock<IDesignation>();
            _mockRule = new Mock<DesignationRule>();
            _controller = new DesignationController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_Designation_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<Designation> { new Designation() };
            _mockRepo.Setup(repo => repo.GetAllDesignation()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllDesignation(), Times.Once);
        }

        [Fact]
        public async Task GetAll_Designation_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllDesignation()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetDesignationById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedDesignation = new Designation { ID = testId };
            _mockRepo.Setup(repo => repo.GetDesignationById(testId)).ReturnsAsync(expectedDesignation);

            // Act
            var result = await _controller.GetDesignationById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedDesignation, okResult.Value);
        }

        [Fact]
        public async Task GetDesignationById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetDesignationById(testId)).ReturnsAsync((Designation)null);

            // Act
            var result = await _controller.GetDesignationById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_Designation_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newDesignation = new Designation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateDesignation(newDesignation)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newDesignation);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_Designation_NullData_ReturnsBadRequest()
        {
            // Arrange
            Designation nullDesignation = null;

            // Act
            var result = await _controller.Create(nullDesignation);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("Designation data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveDesignationForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var designation = new Designation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveDesignationForm(designation)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveDesignationForm(designation);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveDesignationForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            Designation nullDesignation = null;

            // Act
            var result = await _controller.SaveDesignationForm(nullDesignation);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveDesignationForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var designation = new Designation();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveDesignationForm(designation)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveDesignationForm(designation);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
