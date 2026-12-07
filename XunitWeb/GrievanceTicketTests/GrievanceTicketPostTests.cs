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
    public class GrievanceTicketPostTests
    {
        private readonly Mock<IGrievanceTicket> _mockRepo;
        private readonly Mock<GrievanceTicketRule> _mockRule;
        private readonly GrievanceTicketController _controller;

        public GrievanceTicketPostTests()
        {
            _mockRepo = new Mock<IGrievanceTicket>();
            _mockRule = new Mock<GrievanceTicketRule>();
            _controller = new GrievanceTicketController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_GrievanceTicket_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<GrievanceTicket> { new GrievanceTicket() };
            _mockRepo.Setup(repo => repo.GetAllGrievanceTicket()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<GrievanceTicket>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetGrievanceTicketById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testGrievanceTicket = new GrievanceTicket();
            _mockRepo.Setup(repo => repo.GetGrievanceTicketById(testId)).ReturnsAsync(testGrievanceTicket);

            // Act
            var result = await _controller.GetGrievanceTicketById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<GrievanceTicket>(okResult.Value);
        }

        [Fact]
        public async Task GetGrievanceTicketById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetGrievanceTicketById(testId)).ReturnsAsync((GrievanceTicket)null);

            // Act
            var result = await _controller.GetGrievanceTicketById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_GrievanceTicket_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testGrievanceTicket = new GrievanceTicket();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateGrievanceTicket(It.IsAny<GrievanceTicket>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testGrievanceTicket);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_GrievanceTicket_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateGrievanceTicket_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testGrievanceTicket = new GrievanceTicket();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateGrievanceTicket(It.IsAny<GrievanceTicket>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateGrievanceTicket(testGrievanceTicket);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateGrievanceTicket_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testGrievanceTicket = new GrievanceTicket();
            _mockRepo.Setup(repo => repo.UpdateGrievanceTicket(It.IsAny<GrievanceTicket>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateGrievanceTicket(testGrievanceTicket);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveGrievanceTicketForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testGrievanceTicket = new GrievanceTicket();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveGrievanceTicketForm(It.IsAny<GrievanceTicket>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveGrievanceTicketForm(testGrievanceTicket);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveGrievanceTicketForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveGrievanceTicketForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveGrievanceTicketForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testGrievanceTicket = new GrievanceTicket();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveGrievanceTicketForm(It.IsAny<GrievanceTicket>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveGrievanceTicketForm(testGrievanceTicket);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
