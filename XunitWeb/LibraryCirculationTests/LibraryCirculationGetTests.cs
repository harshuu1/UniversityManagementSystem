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
    public class LibraryCirculationControllerTests
    {
        private readonly Mock<ILibraryCirculation> _mockRepo;
        private readonly Mock<LibraryCirculationRule> _mockRule;
        private readonly LibraryCirculationController _controller;

        public LibraryCirculationControllerTests()
        {
            _mockRepo = new Mock<ILibraryCirculation>();
            _mockRule = new Mock<LibraryCirculationRule>();
            _controller = new LibraryCirculationController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_LibraryCirculation_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<LibraryCirculation> { new LibraryCirculation() };
            _mockRepo.Setup(repo => repo.GetAllLibraryCirculation()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllLibraryCirculation(), Times.Once);
        }

        [Fact]
        public async Task GetAll_LibraryCirculation_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllLibraryCirculation()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetLibraryCirculationById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedLibraryCirculation = new LibraryCirculation { ID = testId };
            _mockRepo.Setup(repo => repo.GetLibraryCirculationById(testId)).ReturnsAsync(expectedLibraryCirculation);

            // Act
            var result = await _controller.GetLibraryCirculationById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedLibraryCirculation, okResult.Value);
        }

        [Fact]
        public async Task GetLibraryCirculationById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetLibraryCirculationById(testId)).ReturnsAsync((LibraryCirculation)null);

            // Act
            var result = await _controller.GetLibraryCirculationById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetLibraryBookCopyByLibraryBookId_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedData = new List<LibraryBookCopy> { new LibraryBookCopy() };
            _mockRepo.Setup(repo => repo.GetLibraryBookCopyByLibraryBookId(testId)).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetLibraryBookCopyByLibraryBookId(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
        }

        [Fact]
        public async Task Create_LibraryCirculation_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newLibraryCirculation = new LibraryCirculation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateLibraryCirculation(newLibraryCirculation)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newLibraryCirculation);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_LibraryCirculation_NullData_ReturnsBadRequest()
        {
            // Arrange
            LibraryCirculation nullLibraryCirculation = null;

            // Act
            var result = await _controller.Create(nullLibraryCirculation);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("LibraryCirculation data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveLibraryCirculationForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var librarycirculation = new LibraryCirculation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveLibraryCirculationForm(librarycirculation)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveLibraryCirculationForm(librarycirculation);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveLibraryCirculationForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            LibraryCirculation nullLibraryCirculation = null;

            // Act
            var result = await _controller.SaveLibraryCirculationForm(nullLibraryCirculation);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveLibraryCirculationForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var librarycirculation = new LibraryCirculation();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveLibraryCirculationForm(librarycirculation)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveLibraryCirculationForm(librarycirculation);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
