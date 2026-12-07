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
    public class ResearchPublicationPostTests
    {
        private readonly Mock<IResearchPublication> _mockRepo;
        private readonly Mock<ResearchPublicationRule> _mockRule;
        private readonly ResearchPublicationController _controller;

        public ResearchPublicationPostTests()
        {
            _mockRepo = new Mock<IResearchPublication>();
            _mockRule = new Mock<ResearchPublicationRule>();
            _controller = new ResearchPublicationController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_ResearchPublication_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<ResearchPublication> { new ResearchPublication() };
            _mockRepo.Setup(repo => repo.GetAllResearchPublication()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<ResearchPublication>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetResearchPublicationById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testResearchPublication = new ResearchPublication();
            _mockRepo.Setup(repo => repo.GetResearchPublicationById(testId)).ReturnsAsync(testResearchPublication);

            // Act
            var result = await _controller.GetResearchPublicationById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<ResearchPublication>(okResult.Value);
        }

        [Fact]
        public async Task GetResearchPublicationById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetResearchPublicationById(testId)).ReturnsAsync((ResearchPublication)null);

            // Act
            var result = await _controller.GetResearchPublicationById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_ResearchPublication_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testResearchPublication = new ResearchPublication();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateResearchPublication(It.IsAny<ResearchPublication>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testResearchPublication);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_ResearchPublication_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateResearchPublication_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testResearchPublication = new ResearchPublication();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateResearchPublication(It.IsAny<ResearchPublication>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateResearchPublication(testResearchPublication);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateResearchPublication_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testResearchPublication = new ResearchPublication();
            _mockRepo.Setup(repo => repo.UpdateResearchPublication(It.IsAny<ResearchPublication>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateResearchPublication(testResearchPublication);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveResearchPublicationForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testResearchPublication = new ResearchPublication();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveResearchPublicationForm(It.IsAny<ResearchPublication>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveResearchPublicationForm(testResearchPublication);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveResearchPublicationForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveResearchPublicationForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveResearchPublicationForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testResearchPublication = new ResearchPublication();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveResearchPublicationForm(It.IsAny<ResearchPublication>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveResearchPublicationForm(testResearchPublication);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
