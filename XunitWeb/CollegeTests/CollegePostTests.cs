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
    public class CollegePostTests
    {
        private readonly Mock<ICollege> _mockRepo;
        private readonly Mock<CollegeRule> _mockRule;
        private readonly CollegeController _controller;

        public CollegePostTests()
        {
            _mockRepo = new Mock<ICollege>();
            _mockRule = new Mock<CollegeRule>();
            _controller = new CollegeController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_College_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<College> { new College() };
            _mockRepo.Setup(repo => repo.GetAllCollege()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<College>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetCollegeById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testCollege = new College();
            _mockRepo.Setup(repo => repo.GetCollegeById(testId)).ReturnsAsync(testCollege);

            // Act
            var result = await _controller.GetCollegeById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<College>(okResult.Value);
        }

        [Fact]
        public async Task GetCollegeById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetCollegeById(testId)).ReturnsAsync((College)null);

            // Act
            var result = await _controller.GetCollegeById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Dynamic Parent Field Tests

        [Fact]
        public async Task GetCampusByUniversityId_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testData = new List<College> { new College() };
            _mockRepo.Setup(repo => repo.GetCampusByUniversityId(testId)).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetCampusByUniversityId(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<College>>(okResult.Value);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_College_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testCollege = new College();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateCollege(It.IsAny<College>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testCollege);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_College_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateCollege_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testCollege = new College();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateCollege(It.IsAny<College>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateCollege(testCollege);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateCollege_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testCollege = new College();
            _mockRepo.Setup(repo => repo.UpdateCollege(It.IsAny<College>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateCollege(testCollege);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveCollegeForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testCollege = new College();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveCollegeForm(It.IsAny<College>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveCollegeForm(testCollege);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveCollegeForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveCollegeForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveCollegeForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testCollege = new College();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveCollegeForm(It.IsAny<College>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveCollegeForm(testCollege);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
