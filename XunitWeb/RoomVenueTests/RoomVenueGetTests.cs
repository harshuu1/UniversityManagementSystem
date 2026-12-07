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
    public class RoomVenueControllerTests
    {
        private readonly Mock<IRoomVenue> _mockRepo;
        private readonly Mock<RoomVenueRule> _mockRule;
        private readonly RoomVenueController _controller;

        public RoomVenueControllerTests()
        {
            _mockRepo = new Mock<IRoomVenue>();
            _mockRule = new Mock<RoomVenueRule>();
            _controller = new RoomVenueController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_RoomVenue_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<RoomVenue> { new RoomVenue() };
            _mockRepo.Setup(repo => repo.GetAllRoomVenue()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllRoomVenue(), Times.Once);
        }

        [Fact]
        public async Task GetAll_RoomVenue_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllRoomVenue()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetRoomVenueById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedRoomVenue = new RoomVenue { ID = testId };
            _mockRepo.Setup(repo => repo.GetRoomVenueById(testId)).ReturnsAsync(expectedRoomVenue);

            // Act
            var result = await _controller.GetRoomVenueById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedRoomVenue, okResult.Value);
        }

        [Fact]
        public async Task GetRoomVenueById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetRoomVenueById(testId)).ReturnsAsync((RoomVenue)null);

            // Act
            var result = await _controller.GetRoomVenueById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_RoomVenue_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newRoomVenue = new RoomVenue();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateRoomVenue(newRoomVenue)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newRoomVenue);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_RoomVenue_NullData_ReturnsBadRequest()
        {
            // Arrange
            RoomVenue nullRoomVenue = null;

            // Act
            var result = await _controller.Create(nullRoomVenue);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("RoomVenue data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveRoomVenueForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var roomvenue = new RoomVenue();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveRoomVenueForm(roomvenue)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveRoomVenueForm(roomvenue);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveRoomVenueForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            RoomVenue nullRoomVenue = null;

            // Act
            var result = await _controller.SaveRoomVenueForm(nullRoomVenue);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveRoomVenueForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var roomvenue = new RoomVenue();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveRoomVenueForm(roomvenue)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveRoomVenueForm(roomvenue);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
