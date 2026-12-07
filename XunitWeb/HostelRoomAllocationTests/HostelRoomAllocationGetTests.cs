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
    public class HostelRoomAllocationControllerTests
    {
        private readonly Mock<IHostelRoomAllocation> _mockRepo;
        private readonly Mock<HostelRoomAllocationRule> _mockRule;
        private readonly HostelRoomAllocationController _controller;

        public HostelRoomAllocationControllerTests()
        {
            _mockRepo = new Mock<IHostelRoomAllocation>();
            _mockRule = new Mock<HostelRoomAllocationRule>();
            _controller = new HostelRoomAllocationController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_HostelRoomAllocation_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<HostelRoomAllocation> { new HostelRoomAllocation() };
            _mockRepo.Setup(repo => repo.GetAllHostelRoomAllocation()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllHostelRoomAllocation(), Times.Once);
        }

        [Fact]
        public async Task GetAll_HostelRoomAllocation_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllHostelRoomAllocation()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetHostelRoomAllocationById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedHostelRoomAllocation = new HostelRoomAllocation { ID = testId };
            _mockRepo.Setup(repo => repo.GetHostelRoomAllocationById(testId)).ReturnsAsync(expectedHostelRoomAllocation);

            // Act
            var result = await _controller.GetHostelRoomAllocationById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedHostelRoomAllocation, okResult.Value);
        }

        [Fact]
        public async Task GetHostelRoomAllocationById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetHostelRoomAllocationById(testId)).ReturnsAsync((HostelRoomAllocation)null);

            // Act
            var result = await _controller.GetHostelRoomAllocationById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetHostelBuildingByPlantId_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedData = new List<HostelBuilding> { new HostelBuilding() };
            _mockRepo.Setup(repo => repo.GetHostelBuildingByPlantId(testId)).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetHostelBuildingByPlantId(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
        }

        [Fact]
        public async Task Create_HostelRoomAllocation_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newHostelRoomAllocation = new HostelRoomAllocation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateHostelRoomAllocation(newHostelRoomAllocation)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newHostelRoomAllocation);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_HostelRoomAllocation_NullData_ReturnsBadRequest()
        {
            // Arrange
            HostelRoomAllocation nullHostelRoomAllocation = null;

            // Act
            var result = await _controller.Create(nullHostelRoomAllocation);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("HostelRoomAllocation data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveHostelRoomAllocationForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var hostelroomallocation = new HostelRoomAllocation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveHostelRoomAllocationForm(hostelroomallocation)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveHostelRoomAllocationForm(hostelroomallocation);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveHostelRoomAllocationForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            HostelRoomAllocation nullHostelRoomAllocation = null;

            // Act
            var result = await _controller.SaveHostelRoomAllocationForm(nullHostelRoomAllocation);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveHostelRoomAllocationForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var hostelroomallocation = new HostelRoomAllocation();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveHostelRoomAllocationForm(hostelroomallocation)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveHostelRoomAllocationForm(hostelroomallocation);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
