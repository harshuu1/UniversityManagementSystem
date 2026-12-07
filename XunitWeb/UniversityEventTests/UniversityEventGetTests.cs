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
    public class UniversityEventControllerTests
    {
        private readonly Mock<IUniversityEvent> _mockRepo;
        private readonly Mock<UniversityEventRule> _mockRule;
        private readonly UniversityEventController _controller;

        public UniversityEventControllerTests()
        {
            _mockRepo = new Mock<IUniversityEvent>();
            _mockRule = new Mock<UniversityEventRule>();
            _controller = new UniversityEventController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_UniversityEvent_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<UniversityEvent> { new UniversityEvent() };
            _mockRepo.Setup(repo => repo.GetAllUniversityEvent()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllUniversityEvent(), Times.Once);
        }

        [Fact]
        public async Task GetAll_UniversityEvent_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllUniversityEvent()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetUniversityEventById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedUniversityEvent = new UniversityEvent { ID = testId };
            _mockRepo.Setup(repo => repo.GetUniversityEventById(testId)).ReturnsAsync(expectedUniversityEvent);

            // Act
            var result = await _controller.GetUniversityEventById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedUniversityEvent, okResult.Value);
        }

        [Fact]
        public async Task GetUniversityEventById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetUniversityEventById(testId)).ReturnsAsync((UniversityEvent)null);

            // Act
            var result = await _controller.GetUniversityEventById(testId);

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
        public async Task Create_UniversityEvent_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newUniversityEvent = new UniversityEvent();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateUniversityEvent(newUniversityEvent)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newUniversityEvent);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_UniversityEvent_NullData_ReturnsBadRequest()
        {
            // Arrange
            UniversityEvent nullUniversityEvent = null;

            // Act
            var result = await _controller.Create(nullUniversityEvent);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("UniversityEvent data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveUniversityEventForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var universityevent = new UniversityEvent();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveUniversityEventForm(universityevent)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveUniversityEventForm(universityevent);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveUniversityEventForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            UniversityEvent nullUniversityEvent = null;

            // Act
            var result = await _controller.SaveUniversityEventForm(nullUniversityEvent);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveUniversityEventForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var universityevent = new UniversityEvent();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveUniversityEventForm(universityevent)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveUniversityEventForm(universityevent);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
