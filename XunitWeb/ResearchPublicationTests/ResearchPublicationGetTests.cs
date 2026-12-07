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
    public class ResearchPublicationControllerTests
    {
        private readonly Mock<IResearchPublication> _mockRepo;
        private readonly Mock<ResearchPublicationRule> _mockRule;
        private readonly ResearchPublicationController _controller;

        public ResearchPublicationControllerTests()
        {
            _mockRepo = new Mock<IResearchPublication>();
            _mockRule = new Mock<ResearchPublicationRule>();
            _controller = new ResearchPublicationController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_ResearchPublication_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<ResearchPublication> { new ResearchPublication() };
            _mockRepo.Setup(repo => repo.GetAllResearchPublication()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllResearchPublication(), Times.Once);
        }

        [Fact]
        public async Task GetAll_ResearchPublication_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllResearchPublication()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetResearchPublicationById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedResearchPublication = new ResearchPublication { ID = testId };
            _mockRepo.Setup(repo => repo.GetResearchPublicationById(testId)).ReturnsAsync(expectedResearchPublication);

            // Act
            var result = await _controller.GetResearchPublicationById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResearchPublication, okResult.Value);
        }

        [Fact]
        public async Task GetResearchPublicationById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetResearchPublicationById(testId)).ReturnsAsync((ResearchPublication)null);

            // Act
            var result = await _controller.GetResearchPublicationById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_ResearchPublication_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newResearchPublication = new ResearchPublication();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateResearchPublication(newResearchPublication)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newResearchPublication);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_ResearchPublication_NullData_ReturnsBadRequest()
        {
            // Arrange
            ResearchPublication nullResearchPublication = null;

            // Act
            var result = await _controller.Create(nullResearchPublication);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("ResearchPublication data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveResearchPublicationForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var researchpublication = new ResearchPublication();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveResearchPublicationForm(researchpublication)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveResearchPublicationForm(researchpublication);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveResearchPublicationForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            ResearchPublication nullResearchPublication = null;

            // Act
            var result = await _controller.SaveResearchPublicationForm(nullResearchPublication);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveResearchPublicationForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var researchpublication = new ResearchPublication();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveResearchPublicationForm(researchpublication)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveResearchPublicationForm(researchpublication);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
