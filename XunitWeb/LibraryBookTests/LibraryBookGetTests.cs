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
    public class LibraryBookControllerTests
    {
        private readonly Mock<ILibraryBook> _mockRepo;
        private readonly Mock<LibraryBookRule> _mockRule;
        private readonly LibraryBookController _controller;

        public LibraryBookControllerTests()
        {
            _mockRepo = new Mock<ILibraryBook>();
            _mockRule = new Mock<LibraryBookRule>();
            _controller = new LibraryBookController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_LibraryBook_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<LibraryBook> { new LibraryBook() };
            _mockRepo.Setup(repo => repo.GetAllLibraryBook()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllLibraryBook(), Times.Once);
        }

        [Fact]
        public async Task GetAll_LibraryBook_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllLibraryBook()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetLibraryBookById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedLibraryBook = new LibraryBook { ID = testId };
            _mockRepo.Setup(repo => repo.GetLibraryBookById(testId)).ReturnsAsync(expectedLibraryBook);

            // Act
            var result = await _controller.GetLibraryBookById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedLibraryBook, okResult.Value);
        }

        [Fact]
        public async Task GetLibraryBookById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetLibraryBookById(testId)).ReturnsAsync((LibraryBook)null);

            // Act
            var result = await _controller.GetLibraryBookById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_LibraryBook_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newLibraryBook = new LibraryBook();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateLibraryBook(newLibraryBook)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newLibraryBook);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_LibraryBook_NullData_ReturnsBadRequest()
        {
            // Arrange
            LibraryBook nullLibraryBook = null;

            // Act
            var result = await _controller.Create(nullLibraryBook);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("LibraryBook data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveLibraryBookForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var librarybook = new LibraryBook();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveLibraryBookForm(librarybook)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveLibraryBookForm(librarybook);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveLibraryBookForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            LibraryBook nullLibraryBook = null;

            // Act
            var result = await _controller.SaveLibraryBookForm(nullLibraryBook);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveLibraryBookForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var librarybook = new LibraryBook();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveLibraryBookForm(librarybook)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveLibraryBookForm(librarybook);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
