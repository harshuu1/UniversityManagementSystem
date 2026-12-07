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
    public class RecruiterCompanyControllerTests
    {
        private readonly Mock<IRecruiterCompany> _mockRepo;
        private readonly Mock<RecruiterCompanyRule> _mockRule;
        private readonly RecruiterCompanyController _controller;

        public RecruiterCompanyControllerTests()
        {
            _mockRepo = new Mock<IRecruiterCompany>();
            _mockRule = new Mock<RecruiterCompanyRule>();
            _controller = new RecruiterCompanyController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_RecruiterCompany_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<RecruiterCompany> { new RecruiterCompany() };
            _mockRepo.Setup(repo => repo.GetAllRecruiterCompany()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllRecruiterCompany(), Times.Once);
        }

        [Fact]
        public async Task GetAll_RecruiterCompany_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllRecruiterCompany()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetRecruiterCompanyById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedRecruiterCompany = new RecruiterCompany { ID = testId };
            _mockRepo.Setup(repo => repo.GetRecruiterCompanyById(testId)).ReturnsAsync(expectedRecruiterCompany);

            // Act
            var result = await _controller.GetRecruiterCompanyById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedRecruiterCompany, okResult.Value);
        }

        [Fact]
        public async Task GetRecruiterCompanyById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetRecruiterCompanyById(testId)).ReturnsAsync((RecruiterCompany)null);

            // Act
            var result = await _controller.GetRecruiterCompanyById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_RecruiterCompany_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newRecruiterCompany = new RecruiterCompany();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateRecruiterCompany(newRecruiterCompany)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newRecruiterCompany);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_RecruiterCompany_NullData_ReturnsBadRequest()
        {
            // Arrange
            RecruiterCompany nullRecruiterCompany = null;

            // Act
            var result = await _controller.Create(nullRecruiterCompany);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("RecruiterCompany data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveRecruiterCompanyForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var recruitercompany = new RecruiterCompany();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveRecruiterCompanyForm(recruitercompany)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveRecruiterCompanyForm(recruitercompany);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveRecruiterCompanyForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            RecruiterCompany nullRecruiterCompany = null;

            // Act
            var result = await _controller.SaveRecruiterCompanyForm(nullRecruiterCompany);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveRecruiterCompanyForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var recruitercompany = new RecruiterCompany();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveRecruiterCompanyForm(recruitercompany)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveRecruiterCompanyForm(recruitercompany);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
