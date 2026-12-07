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
    public class GrievanceTicketControllerTests
    {
        private readonly Mock<IGrievanceTicket> _mockRepo;
        private readonly Mock<GrievanceTicketRule> _mockRule;
        private readonly GrievanceTicketController _controller;

        public GrievanceTicketControllerTests()
        {
            _mockRepo = new Mock<IGrievanceTicket>();
            _mockRule = new Mock<GrievanceTicketRule>();
            _controller = new GrievanceTicketController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_GrievanceTicket_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<GrievanceTicket> { new GrievanceTicket() };
            _mockRepo.Setup(repo => repo.GetAllGrievanceTicket()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllGrievanceTicket(), Times.Once);
        }

        [Fact]
        public async Task GetAll_GrievanceTicket_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllGrievanceTicket()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetGrievanceTicketById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedGrievanceTicket = new GrievanceTicket { ID = testId };
            _mockRepo.Setup(repo => repo.GetGrievanceTicketById(testId)).ReturnsAsync(expectedGrievanceTicket);

            // Act
            var result = await _controller.GetGrievanceTicketById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedGrievanceTicket, okResult.Value);
        }

        [Fact]
        public async Task GetGrievanceTicketById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetGrievanceTicketById(testId)).ReturnsAsync((GrievanceTicket)null);

            // Act
            var result = await _controller.GetGrievanceTicketById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_GrievanceTicket_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newGrievanceTicket = new GrievanceTicket();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateGrievanceTicket(newGrievanceTicket)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newGrievanceTicket);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_GrievanceTicket_NullData_ReturnsBadRequest()
        {
            // Arrange
            GrievanceTicket nullGrievanceTicket = null;

            // Act
            var result = await _controller.Create(nullGrievanceTicket);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("GrievanceTicket data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveGrievanceTicketForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var grievanceticket = new GrievanceTicket();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveGrievanceTicketForm(grievanceticket)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveGrievanceTicketForm(grievanceticket);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveGrievanceTicketForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            GrievanceTicket nullGrievanceTicket = null;

            // Act
            var result = await _controller.SaveGrievanceTicketForm(nullGrievanceTicket);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveGrievanceTicketForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var grievanceticket = new GrievanceTicket();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveGrievanceTicketForm(grievanceticket)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveGrievanceTicketForm(grievanceticket);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
