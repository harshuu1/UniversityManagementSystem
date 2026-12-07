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
    public class PlacementOfferPostTests
    {
        private readonly Mock<IPlacementOffer> _mockRepo;
        private readonly Mock<PlacementOfferRule> _mockRule;
        private readonly PlacementOfferController _controller;

        public PlacementOfferPostTests()
        {
            _mockRepo = new Mock<IPlacementOffer>();
            _mockRule = new Mock<PlacementOfferRule>();
            _controller = new PlacementOfferController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_PlacementOffer_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<PlacementOffer> { new PlacementOffer() };
            _mockRepo.Setup(repo => repo.GetAllPlacementOffer()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<PlacementOffer>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetPlacementOfferById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testPlacementOffer = new PlacementOffer();
            _mockRepo.Setup(repo => repo.GetPlacementOfferById(testId)).ReturnsAsync(testPlacementOffer);

            // Act
            var result = await _controller.GetPlacementOfferById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<PlacementOffer>(okResult.Value);
        }

        [Fact]
        public async Task GetPlacementOfferById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetPlacementOfferById(testId)).ReturnsAsync((PlacementOffer)null);

            // Act
            var result = await _controller.GetPlacementOfferById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_PlacementOffer_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testPlacementOffer = new PlacementOffer();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreatePlacementOffer(It.IsAny<PlacementOffer>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testPlacementOffer);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_PlacementOffer_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdatePlacementOffer_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testPlacementOffer = new PlacementOffer();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdatePlacementOffer(It.IsAny<PlacementOffer>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdatePlacementOffer(testPlacementOffer);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdatePlacementOffer_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testPlacementOffer = new PlacementOffer();
            _mockRepo.Setup(repo => repo.UpdatePlacementOffer(It.IsAny<PlacementOffer>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdatePlacementOffer(testPlacementOffer);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SavePlacementOfferForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testPlacementOffer = new PlacementOffer();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SavePlacementOfferForm(It.IsAny<PlacementOffer>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SavePlacementOfferForm(testPlacementOffer);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SavePlacementOfferForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SavePlacementOfferForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SavePlacementOfferForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testPlacementOffer = new PlacementOffer();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SavePlacementOfferForm(It.IsAny<PlacementOffer>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SavePlacementOfferForm(testPlacementOffer);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
