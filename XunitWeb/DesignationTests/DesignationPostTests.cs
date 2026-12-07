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
    public class DesignationPostTests
    {
        private readonly Mock<IDesignation> _mockRepo;
        private readonly Mock<DesignationRule> _mockRule;
        private readonly DesignationController _controller;

        public DesignationPostTests()
        {
            _mockRepo = new Mock<IDesignation>();
            _mockRule = new Mock<DesignationRule>();
            _controller = new DesignationController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_Designation_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<Designation> { new Designation() };
            _mockRepo.Setup(repo => repo.GetAllDesignation()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<Designation>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetDesignationById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testDesignation = new Designation();
            _mockRepo.Setup(repo => repo.GetDesignationById(testId)).ReturnsAsync(testDesignation);

            // Act
            var result = await _controller.GetDesignationById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<Designation>(okResult.Value);
        }

        [Fact]
        public async Task GetDesignationById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetDesignationById(testId)).ReturnsAsync((Designation)null);

            // Act
            var result = await _controller.GetDesignationById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_Designation_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testDesignation = new Designation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateDesignation(It.IsAny<Designation>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testDesignation);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_Designation_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateDesignation_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testDesignation = new Designation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateDesignation(It.IsAny<Designation>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateDesignation(testDesignation);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateDesignation_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testDesignation = new Designation();
            _mockRepo.Setup(repo => repo.UpdateDesignation(It.IsAny<Designation>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateDesignation(testDesignation);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveDesignationForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testDesignation = new Designation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveDesignationForm(It.IsAny<Designation>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveDesignationForm(testDesignation);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveDesignationForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveDesignationForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveDesignationForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testDesignation = new Designation();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveDesignationForm(It.IsAny<Designation>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveDesignationForm(testDesignation);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
