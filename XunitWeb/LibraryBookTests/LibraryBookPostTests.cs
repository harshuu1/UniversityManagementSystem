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
    public class LibraryBookPostTests
    {
        private readonly Mock<ILibraryBook> _mockRepo;
        private readonly Mock<LibraryBookRule> _mockRule;
        private readonly LibraryBookController _controller;

        public LibraryBookPostTests()
        {
            _mockRepo = new Mock<ILibraryBook>();
            _mockRule = new Mock<LibraryBookRule>();
            _controller = new LibraryBookController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_LibraryBook_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<LibraryBook> { new LibraryBook() };
            _mockRepo.Setup(repo => repo.GetAllLibraryBook()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<LibraryBook>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetLibraryBookById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testLibraryBook = new LibraryBook();
            _mockRepo.Setup(repo => repo.GetLibraryBookById(testId)).ReturnsAsync(testLibraryBook);

            // Act
            var result = await _controller.GetLibraryBookById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<LibraryBook>(okResult.Value);
        }

        [Fact]
        public async Task GetLibraryBookById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetLibraryBookById(testId)).ReturnsAsync((LibraryBook)null);

            // Act
            var result = await _controller.GetLibraryBookById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_LibraryBook_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testLibraryBook = new LibraryBook();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateLibraryBook(It.IsAny<LibraryBook>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testLibraryBook);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_LibraryBook_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateLibraryBook_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testLibraryBook = new LibraryBook();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateLibraryBook(It.IsAny<LibraryBook>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateLibraryBook(testLibraryBook);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateLibraryBook_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testLibraryBook = new LibraryBook();
            _mockRepo.Setup(repo => repo.UpdateLibraryBook(It.IsAny<LibraryBook>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateLibraryBook(testLibraryBook);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveLibraryBookForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testLibraryBook = new LibraryBook();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveLibraryBookForm(It.IsAny<LibraryBook>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveLibraryBookForm(testLibraryBook);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveLibraryBookForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveLibraryBookForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveLibraryBookForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testLibraryBook = new LibraryBook();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveLibraryBookForm(It.IsAny<LibraryBook>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveLibraryBookForm(testLibraryBook);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
