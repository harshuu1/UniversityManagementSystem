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
    public class LibraryBookCopyControllerTests
    {
        private readonly Mock<ILibraryBookCopy> _mockRepo;
        private readonly Mock<LibraryBookCopyRule> _mockRule;
        private readonly LibraryBookCopyController _controller;

        public LibraryBookCopyControllerTests()
        {
            _mockRepo = new Mock<ILibraryBookCopy>();
            _mockRule = new Mock<LibraryBookCopyRule>();
            _controller = new LibraryBookCopyController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_LibraryBookCopy_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<LibraryBookCopy> { new LibraryBookCopy() };
            _mockRepo.Setup(repo => repo.GetAllLibraryBookCopy()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllLibraryBookCopy(), Times.Once);
        }

        [Fact]
        public async Task GetAll_LibraryBookCopy_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllLibraryBookCopy()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetLibraryBookCopyById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedLibraryBookCopy = new LibraryBookCopy { ID = testId };
            _mockRepo.Setup(repo => repo.GetLibraryBookCopyById(testId)).ReturnsAsync(expectedLibraryBookCopy);

            // Act
            var result = await _controller.GetLibraryBookCopyById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedLibraryBookCopy, okResult.Value);
        }

        [Fact]
        public async Task GetLibraryBookCopyById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetLibraryBookCopyById(testId)).ReturnsAsync((LibraryBookCopy)null);

            // Act
            var result = await _controller.GetLibraryBookCopyById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_LibraryBookCopy_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newLibraryBookCopy = new LibraryBookCopy();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateLibraryBookCopy(newLibraryBookCopy)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newLibraryBookCopy);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_LibraryBookCopy_NullData_ReturnsBadRequest()
        {
            // Arrange
            LibraryBookCopy nullLibraryBookCopy = null;

            // Act
            var result = await _controller.Create(nullLibraryBookCopy);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("LibraryBookCopy data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveLibraryBookCopyForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var librarybookcopy = new LibraryBookCopy();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveLibraryBookCopyForm(librarybookcopy)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveLibraryBookCopyForm(librarybookcopy);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveLibraryBookCopyForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            LibraryBookCopy nullLibraryBookCopy = null;

            // Act
            var result = await _controller.SaveLibraryBookCopyForm(nullLibraryBookCopy);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveLibraryBookCopyForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var librarybookcopy = new LibraryBookCopy();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveLibraryBookCopyForm(librarybookcopy)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveLibraryBookCopyForm(librarybookcopy);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
