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
    public class UniversityPostTests
    {
        private readonly Mock<IUniversity> _mockRepo;
        private readonly Mock<UniversityRule> _mockRule;
        private readonly UniversityController _controller;

        public UniversityPostTests()
        {
            _mockRepo = new Mock<IUniversity>();
            _mockRule = new Mock<UniversityRule>();
            _controller = new UniversityController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_University_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<University> { new University() };
            _mockRepo.Setup(repo => repo.GetAllUniversity()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<University>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetUniversityById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testUniversity = new University();
            _mockRepo.Setup(repo => repo.GetUniversityById(testId)).ReturnsAsync(testUniversity);

            // Act
            var result = await _controller.GetUniversityById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<University>(okResult.Value);
        }

        [Fact]
        public async Task GetUniversityById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetUniversityById(testId)).ReturnsAsync((University)null);

            // Act
            var result = await _controller.GetUniversityById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_University_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testUniversity = new University();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateUniversity(It.IsAny<University>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testUniversity);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_University_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateUniversity_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testUniversity = new University();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateUniversity(It.IsAny<University>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateUniversity(testUniversity);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateUniversity_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testUniversity = new University();
            _mockRepo.Setup(repo => repo.UpdateUniversity(It.IsAny<University>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateUniversity(testUniversity);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveUniversityForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testUniversity = new University();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveUniversityForm(It.IsAny<University>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveUniversityForm(testUniversity);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveUniversityForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveUniversityForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveUniversityForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testUniversity = new University();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveUniversityForm(It.IsAny<University>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveUniversityForm(testUniversity);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
