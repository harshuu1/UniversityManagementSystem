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
    public class HostelRoomAllocationPostTests
    {
        private readonly Mock<IHostelRoomAllocation> _mockRepo;
        private readonly Mock<HostelRoomAllocationRule> _mockRule;
        private readonly HostelRoomAllocationController _controller;

        public HostelRoomAllocationPostTests()
        {
            _mockRepo = new Mock<IHostelRoomAllocation>();
            _mockRule = new Mock<HostelRoomAllocationRule>();
            _controller = new HostelRoomAllocationController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_HostelRoomAllocation_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<HostelRoomAllocation> { new HostelRoomAllocation() };
            _mockRepo.Setup(repo => repo.GetAllHostelRoomAllocation()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<HostelRoomAllocation>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetHostelRoomAllocationById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testHostelRoomAllocation = new HostelRoomAllocation();
            _mockRepo.Setup(repo => repo.GetHostelRoomAllocationById(testId)).ReturnsAsync(testHostelRoomAllocation);

            // Act
            var result = await _controller.GetHostelRoomAllocationById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<HostelRoomAllocation>(okResult.Value);
        }

        [Fact]
        public async Task GetHostelRoomAllocationById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetHostelRoomAllocationById(testId)).ReturnsAsync((HostelRoomAllocation)null);

            // Act
            var result = await _controller.GetHostelRoomAllocationById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Dynamic Parent Field Tests

        [Fact]
        public async Task GetHostelBuildingByPlantId_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testData = new List<HostelRoomAllocation> { new HostelRoomAllocation() };
            _mockRepo.Setup(repo => repo.GetHostelBuildingByPlantId(testId)).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetHostelBuildingByPlantId(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<HostelRoomAllocation>>(okResult.Value);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_HostelRoomAllocation_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testHostelRoomAllocation = new HostelRoomAllocation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateHostelRoomAllocation(It.IsAny<HostelRoomAllocation>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testHostelRoomAllocation);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_HostelRoomAllocation_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateHostelRoomAllocation_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testHostelRoomAllocation = new HostelRoomAllocation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateHostelRoomAllocation(It.IsAny<HostelRoomAllocation>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateHostelRoomAllocation(testHostelRoomAllocation);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateHostelRoomAllocation_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testHostelRoomAllocation = new HostelRoomAllocation();
            _mockRepo.Setup(repo => repo.UpdateHostelRoomAllocation(It.IsAny<HostelRoomAllocation>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateHostelRoomAllocation(testHostelRoomAllocation);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveHostelRoomAllocationForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testHostelRoomAllocation = new HostelRoomAllocation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveHostelRoomAllocationForm(It.IsAny<HostelRoomAllocation>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveHostelRoomAllocationForm(testHostelRoomAllocation);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveHostelRoomAllocationForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveHostelRoomAllocationForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveHostelRoomAllocationForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testHostelRoomAllocation = new HostelRoomAllocation();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveHostelRoomAllocationForm(It.IsAny<HostelRoomAllocation>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveHostelRoomAllocationForm(testHostelRoomAllocation);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
