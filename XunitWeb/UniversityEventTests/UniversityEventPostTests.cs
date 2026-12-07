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
    public class UniversityEventPostTests
    {
        private readonly Mock<IUniversityEvent> _mockRepo;
        private readonly Mock<UniversityEventRule> _mockRule;
        private readonly UniversityEventController _controller;

        public UniversityEventPostTests()
        {
            _mockRepo = new Mock<IUniversityEvent>();
            _mockRule = new Mock<UniversityEventRule>();
            _controller = new UniversityEventController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_UniversityEvent_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<UniversityEvent> { new UniversityEvent() };
            _mockRepo.Setup(repo => repo.GetAllUniversityEvent()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<UniversityEvent>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetUniversityEventById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testUniversityEvent = new UniversityEvent();
            _mockRepo.Setup(repo => repo.GetUniversityEventById(testId)).ReturnsAsync(testUniversityEvent);

            // Act
            var result = await _controller.GetUniversityEventById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<UniversityEvent>(okResult.Value);
        }

        [Fact]
        public async Task GetUniversityEventById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetUniversityEventById(testId)).ReturnsAsync((UniversityEvent)null);

            // Act
            var result = await _controller.GetUniversityEventById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Dynamic Parent Field Tests

        [Fact]
        public async Task GetRoomVenueByPlantId_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testData = new List<UniversityEvent> { new UniversityEvent() };
            _mockRepo.Setup(repo => repo.GetRoomVenueByPlantId(testId)).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetRoomVenueByPlantId(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<UniversityEvent>>(okResult.Value);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_UniversityEvent_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testUniversityEvent = new UniversityEvent();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateUniversityEvent(It.IsAny<UniversityEvent>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testUniversityEvent);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_UniversityEvent_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateUniversityEvent_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testUniversityEvent = new UniversityEvent();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateUniversityEvent(It.IsAny<UniversityEvent>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateUniversityEvent(testUniversityEvent);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateUniversityEvent_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testUniversityEvent = new UniversityEvent();
            _mockRepo.Setup(repo => repo.UpdateUniversityEvent(It.IsAny<UniversityEvent>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateUniversityEvent(testUniversityEvent);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveUniversityEventForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testUniversityEvent = new UniversityEvent();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveUniversityEventForm(It.IsAny<UniversityEvent>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveUniversityEventForm(testUniversityEvent);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveUniversityEventForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveUniversityEventForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveUniversityEventForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testUniversityEvent = new UniversityEvent();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveUniversityEventForm(It.IsAny<UniversityEvent>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveUniversityEventForm(testUniversityEvent);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
