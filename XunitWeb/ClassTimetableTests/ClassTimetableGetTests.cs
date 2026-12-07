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
    public class ClassTimetableControllerTests
    {
        private readonly Mock<IClassTimetable> _mockRepo;
        private readonly Mock<ClassTimetableRule> _mockRule;
        private readonly ClassTimetableController _controller;

        public ClassTimetableControllerTests()
        {
            _mockRepo = new Mock<IClassTimetable>();
            _mockRule = new Mock<ClassTimetableRule>();
            _controller = new ClassTimetableController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_ClassTimetable_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<ClassTimetable> { new ClassTimetable() };
            _mockRepo.Setup(repo => repo.GetAllClassTimetable()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllClassTimetable(), Times.Once);
        }

        [Fact]
        public async Task GetAll_ClassTimetable_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllClassTimetable()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetClassTimetableById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedClassTimetable = new ClassTimetable { ID = testId };
            _mockRepo.Setup(repo => repo.GetClassTimetableById(testId)).ReturnsAsync(expectedClassTimetable);

            // Act
            var result = await _controller.GetClassTimetableById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedClassTimetable, okResult.Value);
        }

        [Fact]
        public async Task GetClassTimetableById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetClassTimetableById(testId)).ReturnsAsync((ClassTimetable)null);

            // Act
            var result = await _controller.GetClassTimetableById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetRoomVenueByPlantId_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedData = new List<RoomVenue> { new RoomVenue() };
            _mockRepo.Setup(repo => repo.GetRoomVenueByPlantId(testId)).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetRoomVenueByPlantId(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
        }

        [Fact]
        public async Task Create_ClassTimetable_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newClassTimetable = new ClassTimetable();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateClassTimetable(newClassTimetable)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newClassTimetable);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_ClassTimetable_NullData_ReturnsBadRequest()
        {
            // Arrange
            ClassTimetable nullClassTimetable = null;

            // Act
            var result = await _controller.Create(nullClassTimetable);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("ClassTimetable data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveClassTimetableForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var classtimetable = new ClassTimetable();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveClassTimetableForm(classtimetable)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveClassTimetableForm(classtimetable);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveClassTimetableForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            ClassTimetable nullClassTimetable = null;

            // Act
            var result = await _controller.SaveClassTimetableForm(nullClassTimetable);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveClassTimetableForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var classtimetable = new ClassTimetable();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveClassTimetableForm(classtimetable)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveClassTimetableForm(classtimetable);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
