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
    public class ClassTimetablePostTests
    {
        private readonly Mock<IClassTimetable> _mockRepo;
        private readonly Mock<ClassTimetableRule> _mockRule;
        private readonly ClassTimetableController _controller;

        public ClassTimetablePostTests()
        {
            _mockRepo = new Mock<IClassTimetable>();
            _mockRule = new Mock<ClassTimetableRule>();
            _controller = new ClassTimetableController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_ClassTimetable_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<ClassTimetable> { new ClassTimetable() };
            _mockRepo.Setup(repo => repo.GetAllClassTimetable()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<ClassTimetable>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetClassTimetableById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testClassTimetable = new ClassTimetable();
            _mockRepo.Setup(repo => repo.GetClassTimetableById(testId)).ReturnsAsync(testClassTimetable);

            // Act
            var result = await _controller.GetClassTimetableById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<ClassTimetable>(okResult.Value);
        }

        [Fact]
        public async Task GetClassTimetableById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetClassTimetableById(testId)).ReturnsAsync((ClassTimetable)null);

            // Act
            var result = await _controller.GetClassTimetableById(testId);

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
            var testData = new List<ClassTimetable> { new ClassTimetable() };
            _mockRepo.Setup(repo => repo.GetRoomVenueByPlantId(testId)).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetRoomVenueByPlantId(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<ClassTimetable>>(okResult.Value);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_ClassTimetable_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testClassTimetable = new ClassTimetable();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateClassTimetable(It.IsAny<ClassTimetable>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testClassTimetable);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_ClassTimetable_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateClassTimetable_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testClassTimetable = new ClassTimetable();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateClassTimetable(It.IsAny<ClassTimetable>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateClassTimetable(testClassTimetable);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateClassTimetable_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testClassTimetable = new ClassTimetable();
            _mockRepo.Setup(repo => repo.UpdateClassTimetable(It.IsAny<ClassTimetable>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateClassTimetable(testClassTimetable);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveClassTimetableForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testClassTimetable = new ClassTimetable();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveClassTimetableForm(It.IsAny<ClassTimetable>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveClassTimetableForm(testClassTimetable);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveClassTimetableForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveClassTimetableForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveClassTimetableForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testClassTimetable = new ClassTimetable();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveClassTimetableForm(It.IsAny<ClassTimetable>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveClassTimetableForm(testClassTimetable);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
