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
    public class RoomVenuePostTests
    {
        private readonly Mock<IRoomVenue> _mockRepo;
        private readonly Mock<RoomVenueRule> _mockRule;
        private readonly RoomVenueController _controller;

        public RoomVenuePostTests()
        {
            _mockRepo = new Mock<IRoomVenue>();
            _mockRule = new Mock<RoomVenueRule>();
            _controller = new RoomVenueController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_RoomVenue_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<RoomVenue> { new RoomVenue() };
            _mockRepo.Setup(repo => repo.GetAllRoomVenue()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<RoomVenue>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetRoomVenueById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testRoomVenue = new RoomVenue();
            _mockRepo.Setup(repo => repo.GetRoomVenueById(testId)).ReturnsAsync(testRoomVenue);

            // Act
            var result = await _controller.GetRoomVenueById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<RoomVenue>(okResult.Value);
        }

        [Fact]
        public async Task GetRoomVenueById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetRoomVenueById(testId)).ReturnsAsync((RoomVenue)null);

            // Act
            var result = await _controller.GetRoomVenueById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_RoomVenue_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testRoomVenue = new RoomVenue();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateRoomVenue(It.IsAny<RoomVenue>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testRoomVenue);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_RoomVenue_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateRoomVenue_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testRoomVenue = new RoomVenue();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateRoomVenue(It.IsAny<RoomVenue>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateRoomVenue(testRoomVenue);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateRoomVenue_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testRoomVenue = new RoomVenue();
            _mockRepo.Setup(repo => repo.UpdateRoomVenue(It.IsAny<RoomVenue>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateRoomVenue(testRoomVenue);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveRoomVenueForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testRoomVenue = new RoomVenue();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveRoomVenueForm(It.IsAny<RoomVenue>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveRoomVenueForm(testRoomVenue);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveRoomVenueForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveRoomVenueForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveRoomVenueForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testRoomVenue = new RoomVenue();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveRoomVenueForm(It.IsAny<RoomVenue>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveRoomVenueForm(testRoomVenue);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
