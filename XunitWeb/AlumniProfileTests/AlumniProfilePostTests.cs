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
    public class AlumniProfilePostTests
    {
        private readonly Mock<IAlumniProfile> _mockRepo;
        private readonly Mock<AlumniProfileRule> _mockRule;
        private readonly AlumniProfileController _controller;

        public AlumniProfilePostTests()
        {
            _mockRepo = new Mock<IAlumniProfile>();
            _mockRule = new Mock<AlumniProfileRule>();
            _controller = new AlumniProfileController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_AlumniProfile_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<AlumniProfile> { new AlumniProfile() };
            _mockRepo.Setup(repo => repo.GetAllAlumniProfile()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<AlumniProfile>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetAlumniProfileById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testAlumniProfile = new AlumniProfile();
            _mockRepo.Setup(repo => repo.GetAlumniProfileById(testId)).ReturnsAsync(testAlumniProfile);

            // Act
            var result = await _controller.GetAlumniProfileById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<AlumniProfile>(okResult.Value);
        }

        [Fact]
        public async Task GetAlumniProfileById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetAlumniProfileById(testId)).ReturnsAsync((AlumniProfile)null);

            // Act
            var result = await _controller.GetAlumniProfileById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_AlumniProfile_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testAlumniProfile = new AlumniProfile();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateAlumniProfile(It.IsAny<AlumniProfile>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testAlumniProfile);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_AlumniProfile_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateAlumniProfile_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testAlumniProfile = new AlumniProfile();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateAlumniProfile(It.IsAny<AlumniProfile>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateAlumniProfile(testAlumniProfile);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateAlumniProfile_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testAlumniProfile = new AlumniProfile();
            _mockRepo.Setup(repo => repo.UpdateAlumniProfile(It.IsAny<AlumniProfile>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateAlumniProfile(testAlumniProfile);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveAlumniProfileForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testAlumniProfile = new AlumniProfile();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveAlumniProfileForm(It.IsAny<AlumniProfile>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveAlumniProfileForm(testAlumniProfile);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveAlumniProfileForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveAlumniProfileForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveAlumniProfileForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testAlumniProfile = new AlumniProfile();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveAlumniProfileForm(It.IsAny<AlumniProfile>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveAlumniProfileForm(testAlumniProfile);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
