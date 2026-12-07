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
    public class ScholarshipSchemePostTests
    {
        private readonly Mock<IScholarshipScheme> _mockRepo;
        private readonly Mock<ScholarshipSchemeRule> _mockRule;
        private readonly ScholarshipSchemeController _controller;

        public ScholarshipSchemePostTests()
        {
            _mockRepo = new Mock<IScholarshipScheme>();
            _mockRule = new Mock<ScholarshipSchemeRule>();
            _controller = new ScholarshipSchemeController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_ScholarshipScheme_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<ScholarshipScheme> { new ScholarshipScheme() };
            _mockRepo.Setup(repo => repo.GetAllScholarshipScheme()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<ScholarshipScheme>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetScholarshipSchemeById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testScholarshipScheme = new ScholarshipScheme();
            _mockRepo.Setup(repo => repo.GetScholarshipSchemeById(testId)).ReturnsAsync(testScholarshipScheme);

            // Act
            var result = await _controller.GetScholarshipSchemeById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<ScholarshipScheme>(okResult.Value);
        }

        [Fact]
        public async Task GetScholarshipSchemeById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetScholarshipSchemeById(testId)).ReturnsAsync((ScholarshipScheme)null);

            // Act
            var result = await _controller.GetScholarshipSchemeById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_ScholarshipScheme_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testScholarshipScheme = new ScholarshipScheme();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateScholarshipScheme(It.IsAny<ScholarshipScheme>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testScholarshipScheme);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_ScholarshipScheme_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateScholarshipScheme_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testScholarshipScheme = new ScholarshipScheme();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateScholarshipScheme(It.IsAny<ScholarshipScheme>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateScholarshipScheme(testScholarshipScheme);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateScholarshipScheme_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testScholarshipScheme = new ScholarshipScheme();
            _mockRepo.Setup(repo => repo.UpdateScholarshipScheme(It.IsAny<ScholarshipScheme>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateScholarshipScheme(testScholarshipScheme);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveScholarshipSchemeForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testScholarshipScheme = new ScholarshipScheme();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveScholarshipSchemeForm(It.IsAny<ScholarshipScheme>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveScholarshipSchemeForm(testScholarshipScheme);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveScholarshipSchemeForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveScholarshipSchemeForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveScholarshipSchemeForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testScholarshipScheme = new ScholarshipScheme();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveScholarshipSchemeForm(It.IsAny<ScholarshipScheme>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveScholarshipSchemeForm(testScholarshipScheme);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
