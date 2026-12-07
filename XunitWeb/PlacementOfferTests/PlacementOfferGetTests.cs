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
    public class PlacementOfferControllerTests
    {
        private readonly Mock<IPlacementOffer> _mockRepo;
        private readonly Mock<PlacementOfferRule> _mockRule;
        private readonly PlacementOfferController _controller;

        public PlacementOfferControllerTests()
        {
            _mockRepo = new Mock<IPlacementOffer>();
            _mockRule = new Mock<PlacementOfferRule>();
            _controller = new PlacementOfferController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_PlacementOffer_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<PlacementOffer> { new PlacementOffer() };
            _mockRepo.Setup(repo => repo.GetAllPlacementOffer()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllPlacementOffer(), Times.Once);
        }

        [Fact]
        public async Task GetAll_PlacementOffer_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllPlacementOffer()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetPlacementOfferById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedPlacementOffer = new PlacementOffer { ID = testId };
            _mockRepo.Setup(repo => repo.GetPlacementOfferById(testId)).ReturnsAsync(expectedPlacementOffer);

            // Act
            var result = await _controller.GetPlacementOfferById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedPlacementOffer, okResult.Value);
        }

        [Fact]
        public async Task GetPlacementOfferById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetPlacementOfferById(testId)).ReturnsAsync((PlacementOffer)null);

            // Act
            var result = await _controller.GetPlacementOfferById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_PlacementOffer_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newPlacementOffer = new PlacementOffer();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreatePlacementOffer(newPlacementOffer)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newPlacementOffer);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_PlacementOffer_NullData_ReturnsBadRequest()
        {
            // Arrange
            PlacementOffer nullPlacementOffer = null;

            // Act
            var result = await _controller.Create(nullPlacementOffer);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("PlacementOffer data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SavePlacementOfferForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var placementoffer = new PlacementOffer();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SavePlacementOfferForm(placementoffer)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SavePlacementOfferForm(placementoffer);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SavePlacementOfferForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            PlacementOffer nullPlacementOffer = null;

            // Act
            var result = await _controller.SavePlacementOfferForm(nullPlacementOffer);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SavePlacementOfferForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var placementoffer = new PlacementOffer();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SavePlacementOfferForm(placementoffer)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SavePlacementOfferForm(placementoffer);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
