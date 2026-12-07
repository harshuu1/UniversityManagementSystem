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
    public class AcademicCouncilMeetingControllerTests
    {
        private readonly Mock<IAcademicCouncilMeeting> _mockRepo;
        private readonly Mock<AcademicCouncilMeetingRule> _mockRule;
        private readonly AcademicCouncilMeetingController _controller;

        public AcademicCouncilMeetingControllerTests()
        {
            _mockRepo = new Mock<IAcademicCouncilMeeting>();
            _mockRule = new Mock<AcademicCouncilMeetingRule>();
            _controller = new AcademicCouncilMeetingController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_AcademicCouncilMeeting_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<AcademicCouncilMeeting> { new AcademicCouncilMeeting() };
            _mockRepo.Setup(repo => repo.GetAllAcademicCouncilMeeting()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllAcademicCouncilMeeting(), Times.Once);
        }

        [Fact]
        public async Task GetAll_AcademicCouncilMeeting_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllAcademicCouncilMeeting()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetAcademicCouncilMeetingById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedAcademicCouncilMeeting = new AcademicCouncilMeeting { ID = testId };
            _mockRepo.Setup(repo => repo.GetAcademicCouncilMeetingById(testId)).ReturnsAsync(expectedAcademicCouncilMeeting);

            // Act
            var result = await _controller.GetAcademicCouncilMeetingById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedAcademicCouncilMeeting, okResult.Value);
        }

        [Fact]
        public async Task GetAcademicCouncilMeetingById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetAcademicCouncilMeetingById(testId)).ReturnsAsync((AcademicCouncilMeeting)null);

            // Act
            var result = await _controller.GetAcademicCouncilMeetingById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_AcademicCouncilMeeting_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newAcademicCouncilMeeting = new AcademicCouncilMeeting();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateAcademicCouncilMeeting(newAcademicCouncilMeeting)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newAcademicCouncilMeeting);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_AcademicCouncilMeeting_NullData_ReturnsBadRequest()
        {
            // Arrange
            AcademicCouncilMeeting nullAcademicCouncilMeeting = null;

            // Act
            var result = await _controller.Create(nullAcademicCouncilMeeting);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("AcademicCouncilMeeting data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveAcademicCouncilMeetingForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var academiccouncilmeeting = new AcademicCouncilMeeting();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveAcademicCouncilMeetingForm(academiccouncilmeeting)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveAcademicCouncilMeetingForm(academiccouncilmeeting);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveAcademicCouncilMeetingForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            AcademicCouncilMeeting nullAcademicCouncilMeeting = null;

            // Act
            var result = await _controller.SaveAcademicCouncilMeetingForm(nullAcademicCouncilMeeting);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveAcademicCouncilMeetingForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var academiccouncilmeeting = new AcademicCouncilMeeting();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveAcademicCouncilMeetingForm(academiccouncilmeeting)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveAcademicCouncilMeetingForm(academiccouncilmeeting);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
