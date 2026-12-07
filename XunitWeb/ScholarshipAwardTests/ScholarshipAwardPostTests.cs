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
    public class ScholarshipAwardPostTests
    {
        private readonly Mock<IScholarshipAward> _mockRepo;
        private readonly Mock<ScholarshipAwardRule> _mockRule;
        private readonly ScholarshipAwardController _controller;

        public ScholarshipAwardPostTests()
        {
            _mockRepo = new Mock<IScholarshipAward>();
            _mockRule = new Mock<ScholarshipAwardRule>();
            _controller = new ScholarshipAwardController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_ScholarshipAward_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<ScholarshipAward> { new ScholarshipAward() };
            _mockRepo.Setup(repo => repo.GetAllScholarshipAward()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<ScholarshipAward>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetScholarshipAwardById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testScholarshipAward = new ScholarshipAward();
            _mockRepo.Setup(repo => repo.GetScholarshipAwardById(testId)).ReturnsAsync(testScholarshipAward);

            // Act
            var result = await _controller.GetScholarshipAwardById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<ScholarshipAward>(okResult.Value);
        }

        [Fact]
        public async Task GetScholarshipAwardById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetScholarshipAwardById(testId)).ReturnsAsync((ScholarshipAward)null);

            // Act
            var result = await _controller.GetScholarshipAwardById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_ScholarshipAward_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testScholarshipAward = new ScholarshipAward();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateScholarshipAward(It.IsAny<ScholarshipAward>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testScholarshipAward);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_ScholarshipAward_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateScholarshipAward_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testScholarshipAward = new ScholarshipAward();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateScholarshipAward(It.IsAny<ScholarshipAward>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateScholarshipAward(testScholarshipAward);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateScholarshipAward_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testScholarshipAward = new ScholarshipAward();
            _mockRepo.Setup(repo => repo.UpdateScholarshipAward(It.IsAny<ScholarshipAward>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateScholarshipAward(testScholarshipAward);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveScholarshipAwardForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testScholarshipAward = new ScholarshipAward();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveScholarshipAwardForm(It.IsAny<ScholarshipAward>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveScholarshipAwardForm(testScholarshipAward);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveScholarshipAwardForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveScholarshipAwardForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveScholarshipAwardForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testScholarshipAward = new ScholarshipAward();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveScholarshipAwardForm(It.IsAny<ScholarshipAward>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveScholarshipAwardForm(testScholarshipAward);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
