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
    public class AttendanceRecordControllerTests
    {
        private readonly Mock<IAttendanceRecord> _mockRepo;
        private readonly Mock<AttendanceRecordRule> _mockRule;
        private readonly AttendanceRecordController _controller;

        public AttendanceRecordControllerTests()
        {
            _mockRepo = new Mock<IAttendanceRecord>();
            _mockRule = new Mock<AttendanceRecordRule>();
            _controller = new AttendanceRecordController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_AttendanceRecord_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<AttendanceRecord> { new AttendanceRecord() };
            _mockRepo.Setup(repo => repo.GetAllAttendanceRecord()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllAttendanceRecord(), Times.Once);
        }

        [Fact]
        public async Task GetAll_AttendanceRecord_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllAttendanceRecord()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetAttendanceRecordById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedAttendanceRecord = new AttendanceRecord { ID = testId };
            _mockRepo.Setup(repo => repo.GetAttendanceRecordById(testId)).ReturnsAsync(expectedAttendanceRecord);

            // Act
            var result = await _controller.GetAttendanceRecordById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedAttendanceRecord, okResult.Value);
        }

        [Fact]
        public async Task GetAttendanceRecordById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetAttendanceRecordById(testId)).ReturnsAsync((AttendanceRecord)null);

            // Act
            var result = await _controller.GetAttendanceRecordById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_AttendanceRecord_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newAttendanceRecord = new AttendanceRecord();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateAttendanceRecord(newAttendanceRecord)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newAttendanceRecord);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_AttendanceRecord_NullData_ReturnsBadRequest()
        {
            // Arrange
            AttendanceRecord nullAttendanceRecord = null;

            // Act
            var result = await _controller.Create(nullAttendanceRecord);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("AttendanceRecord data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveAttendanceRecordForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var attendancerecord = new AttendanceRecord();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveAttendanceRecordForm(attendancerecord)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveAttendanceRecordForm(attendancerecord);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveAttendanceRecordForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            AttendanceRecord nullAttendanceRecord = null;

            // Act
            var result = await _controller.SaveAttendanceRecordForm(nullAttendanceRecord);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveAttendanceRecordForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var attendancerecord = new AttendanceRecord();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveAttendanceRecordForm(attendancerecord)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveAttendanceRecordForm(attendancerecord);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
