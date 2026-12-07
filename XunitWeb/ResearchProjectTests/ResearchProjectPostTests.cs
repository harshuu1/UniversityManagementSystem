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
    public class ResearchProjectPostTests
    {
        private readonly Mock<IResearchProject> _mockRepo;
        private readonly Mock<ResearchProjectRule> _mockRule;
        private readonly ResearchProjectController _controller;

        public ResearchProjectPostTests()
        {
            _mockRepo = new Mock<IResearchProject>();
            _mockRule = new Mock<ResearchProjectRule>();
            _controller = new ResearchProjectController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_ResearchProject_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<ResearchProject> { new ResearchProject() };
            _mockRepo.Setup(repo => repo.GetAllResearchProject()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<ResearchProject>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetResearchProjectById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testResearchProject = new ResearchProject();
            _mockRepo.Setup(repo => repo.GetResearchProjectById(testId)).ReturnsAsync(testResearchProject);

            // Act
            var result = await _controller.GetResearchProjectById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<ResearchProject>(okResult.Value);
        }

        [Fact]
        public async Task GetResearchProjectById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetResearchProjectById(testId)).ReturnsAsync((ResearchProject)null);

            // Act
            var result = await _controller.GetResearchProjectById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_ResearchProject_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testResearchProject = new ResearchProject();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateResearchProject(It.IsAny<ResearchProject>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testResearchProject);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_ResearchProject_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateResearchProject_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testResearchProject = new ResearchProject();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateResearchProject(It.IsAny<ResearchProject>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateResearchProject(testResearchProject);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateResearchProject_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testResearchProject = new ResearchProject();
            _mockRepo.Setup(repo => repo.UpdateResearchProject(It.IsAny<ResearchProject>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateResearchProject(testResearchProject);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveResearchProjectForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testResearchProject = new ResearchProject();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveResearchProjectForm(It.IsAny<ResearchProject>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveResearchProjectForm(testResearchProject);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveResearchProjectForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveResearchProjectForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveResearchProjectForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testResearchProject = new ResearchProject();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveResearchProjectForm(It.IsAny<ResearchProject>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveResearchProjectForm(testResearchProject);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
