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
    public class AlumniProfileControllerTests
    {
        private readonly Mock<IAlumniProfile> _mockRepo;
        private readonly Mock<AlumniProfileRule> _mockRule;
        private readonly AlumniProfileController _controller;

        public AlumniProfileControllerTests()
        {
            _mockRepo = new Mock<IAlumniProfile>();
            _mockRule = new Mock<AlumniProfileRule>();
            _controller = new AlumniProfileController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_AlumniProfile_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<AlumniProfile> { new AlumniProfile() };
            _mockRepo.Setup(repo => repo.GetAllAlumniProfile()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllAlumniProfile(), Times.Once);
        }

        [Fact]
        public async Task GetAll_AlumniProfile_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllAlumniProfile()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetAlumniProfileById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedAlumniProfile = new AlumniProfile { ID = testId };
            _mockRepo.Setup(repo => repo.GetAlumniProfileById(testId)).ReturnsAsync(expectedAlumniProfile);

            // Act
            var result = await _controller.GetAlumniProfileById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedAlumniProfile, okResult.Value);
        }

        [Fact]
        public async Task GetAlumniProfileById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetAlumniProfileById(testId)).ReturnsAsync((AlumniProfile)null);

            // Act
            var result = await _controller.GetAlumniProfileById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_AlumniProfile_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newAlumniProfile = new AlumniProfile();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateAlumniProfile(newAlumniProfile)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newAlumniProfile);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_AlumniProfile_NullData_ReturnsBadRequest()
        {
            // Arrange
            AlumniProfile nullAlumniProfile = null;

            // Act
            var result = await _controller.Create(nullAlumniProfile);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("AlumniProfile data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveAlumniProfileForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var alumniprofile = new AlumniProfile();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveAlumniProfileForm(alumniprofile)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveAlumniProfileForm(alumniprofile);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveAlumniProfileForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            AlumniProfile nullAlumniProfile = null;

            // Act
            var result = await _controller.SaveAlumniProfileForm(nullAlumniProfile);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveAlumniProfileForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var alumniprofile = new AlumniProfile();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveAlumniProfileForm(alumniprofile)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveAlumniProfileForm(alumniprofile);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
