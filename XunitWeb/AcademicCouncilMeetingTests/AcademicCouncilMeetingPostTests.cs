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
    public class AcademicCouncilMeetingPostTests
    {
        private readonly Mock<IAcademicCouncilMeeting> _mockRepo;
        private readonly Mock<AcademicCouncilMeetingRule> _mockRule;
        private readonly AcademicCouncilMeetingController _controller;

        public AcademicCouncilMeetingPostTests()
        {
            _mockRepo = new Mock<IAcademicCouncilMeeting>();
            _mockRule = new Mock<AcademicCouncilMeetingRule>();
            _controller = new AcademicCouncilMeetingController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_AcademicCouncilMeeting_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<AcademicCouncilMeeting> { new AcademicCouncilMeeting() };
            _mockRepo.Setup(repo => repo.GetAllAcademicCouncilMeeting()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<AcademicCouncilMeeting>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetAcademicCouncilMeetingById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testAcademicCouncilMeeting = new AcademicCouncilMeeting();
            _mockRepo.Setup(repo => repo.GetAcademicCouncilMeetingById(testId)).ReturnsAsync(testAcademicCouncilMeeting);

            // Act
            var result = await _controller.GetAcademicCouncilMeetingById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<AcademicCouncilMeeting>(okResult.Value);
        }

        [Fact]
        public async Task GetAcademicCouncilMeetingById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetAcademicCouncilMeetingById(testId)).ReturnsAsync((AcademicCouncilMeeting)null);

            // Act
            var result = await _controller.GetAcademicCouncilMeetingById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_AcademicCouncilMeeting_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testAcademicCouncilMeeting = new AcademicCouncilMeeting();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateAcademicCouncilMeeting(It.IsAny<AcademicCouncilMeeting>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testAcademicCouncilMeeting);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_AcademicCouncilMeeting_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateAcademicCouncilMeeting_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testAcademicCouncilMeeting = new AcademicCouncilMeeting();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateAcademicCouncilMeeting(It.IsAny<AcademicCouncilMeeting>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateAcademicCouncilMeeting(testAcademicCouncilMeeting);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateAcademicCouncilMeeting_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testAcademicCouncilMeeting = new AcademicCouncilMeeting();
            _mockRepo.Setup(repo => repo.UpdateAcademicCouncilMeeting(It.IsAny<AcademicCouncilMeeting>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateAcademicCouncilMeeting(testAcademicCouncilMeeting);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveAcademicCouncilMeetingForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testAcademicCouncilMeeting = new AcademicCouncilMeeting();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveAcademicCouncilMeetingForm(It.IsAny<AcademicCouncilMeeting>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveAcademicCouncilMeetingForm(testAcademicCouncilMeeting);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveAcademicCouncilMeetingForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveAcademicCouncilMeetingForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveAcademicCouncilMeetingForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testAcademicCouncilMeeting = new AcademicCouncilMeeting();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveAcademicCouncilMeetingForm(It.IsAny<AcademicCouncilMeeting>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveAcademicCouncilMeetingForm(testAcademicCouncilMeeting);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
