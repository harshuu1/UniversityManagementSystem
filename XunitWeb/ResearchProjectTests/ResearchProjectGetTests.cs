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
    public class ResearchProjectControllerTests
    {
        private readonly Mock<IResearchProject> _mockRepo;
        private readonly Mock<ResearchProjectRule> _mockRule;
        private readonly ResearchProjectController _controller;

        public ResearchProjectControllerTests()
        {
            _mockRepo = new Mock<IResearchProject>();
            _mockRule = new Mock<ResearchProjectRule>();
            _controller = new ResearchProjectController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_ResearchProject_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<ResearchProject> { new ResearchProject() };
            _mockRepo.Setup(repo => repo.GetAllResearchProject()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllResearchProject(), Times.Once);
        }

        [Fact]
        public async Task GetAll_ResearchProject_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllResearchProject()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetResearchProjectById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedResearchProject = new ResearchProject { ID = testId };
            _mockRepo.Setup(repo => repo.GetResearchProjectById(testId)).ReturnsAsync(expectedResearchProject);

            // Act
            var result = await _controller.GetResearchProjectById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResearchProject, okResult.Value);
        }

        [Fact]
        public async Task GetResearchProjectById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetResearchProjectById(testId)).ReturnsAsync((ResearchProject)null);

            // Act
            var result = await _controller.GetResearchProjectById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_ResearchProject_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newResearchProject = new ResearchProject();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateResearchProject(newResearchProject)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newResearchProject);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_ResearchProject_NullData_ReturnsBadRequest()
        {
            // Arrange
            ResearchProject nullResearchProject = null;

            // Act
            var result = await _controller.Create(nullResearchProject);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("ResearchProject data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveResearchProjectForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var researchproject = new ResearchProject();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveResearchProjectForm(researchproject)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveResearchProjectForm(researchproject);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveResearchProjectForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            ResearchProject nullResearchProject = null;

            // Act
            var result = await _controller.SaveResearchProjectForm(nullResearchProject);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveResearchProjectForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var researchproject = new ResearchProject();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveResearchProjectForm(researchproject)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveResearchProjectForm(researchproject);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
