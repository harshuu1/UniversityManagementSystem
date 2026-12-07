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
    public class AttendanceRecordPostTests
    {
        private readonly Mock<IAttendanceRecord> _mockRepo;
        private readonly Mock<AttendanceRecordRule> _mockRule;
        private readonly AttendanceRecordController _controller;

        public AttendanceRecordPostTests()
        {
            _mockRepo = new Mock<IAttendanceRecord>();
            _mockRule = new Mock<AttendanceRecordRule>();
            _controller = new AttendanceRecordController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_AttendanceRecord_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<AttendanceRecord> { new AttendanceRecord() };
            _mockRepo.Setup(repo => repo.GetAllAttendanceRecord()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<AttendanceRecord>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetAttendanceRecordById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testAttendanceRecord = new AttendanceRecord();
            _mockRepo.Setup(repo => repo.GetAttendanceRecordById(testId)).ReturnsAsync(testAttendanceRecord);

            // Act
            var result = await _controller.GetAttendanceRecordById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<AttendanceRecord>(okResult.Value);
        }

        [Fact]
        public async Task GetAttendanceRecordById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetAttendanceRecordById(testId)).ReturnsAsync((AttendanceRecord)null);

            // Act
            var result = await _controller.GetAttendanceRecordById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_AttendanceRecord_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testAttendanceRecord = new AttendanceRecord();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateAttendanceRecord(It.IsAny<AttendanceRecord>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testAttendanceRecord);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_AttendanceRecord_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateAttendanceRecord_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testAttendanceRecord = new AttendanceRecord();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateAttendanceRecord(It.IsAny<AttendanceRecord>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateAttendanceRecord(testAttendanceRecord);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateAttendanceRecord_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testAttendanceRecord = new AttendanceRecord();
            _mockRepo.Setup(repo => repo.UpdateAttendanceRecord(It.IsAny<AttendanceRecord>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateAttendanceRecord(testAttendanceRecord);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveAttendanceRecordForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testAttendanceRecord = new AttendanceRecord();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveAttendanceRecordForm(It.IsAny<AttendanceRecord>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveAttendanceRecordForm(testAttendanceRecord);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveAttendanceRecordForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveAttendanceRecordForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveAttendanceRecordForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testAttendanceRecord = new AttendanceRecord();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveAttendanceRecordForm(It.IsAny<AttendanceRecord>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveAttendanceRecordForm(testAttendanceRecord);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
