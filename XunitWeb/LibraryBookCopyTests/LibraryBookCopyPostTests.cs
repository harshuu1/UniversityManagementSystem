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
    public class LibraryBookCopyPostTests
    {
        private readonly Mock<ILibraryBookCopy> _mockRepo;
        private readonly Mock<LibraryBookCopyRule> _mockRule;
        private readonly LibraryBookCopyController _controller;

        public LibraryBookCopyPostTests()
        {
            _mockRepo = new Mock<ILibraryBookCopy>();
            _mockRule = new Mock<LibraryBookCopyRule>();
            _controller = new LibraryBookCopyController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_LibraryBookCopy_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<LibraryBookCopy> { new LibraryBookCopy() };
            _mockRepo.Setup(repo => repo.GetAllLibraryBookCopy()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<LibraryBookCopy>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetLibraryBookCopyById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testLibraryBookCopy = new LibraryBookCopy();
            _mockRepo.Setup(repo => repo.GetLibraryBookCopyById(testId)).ReturnsAsync(testLibraryBookCopy);

            // Act
            var result = await _controller.GetLibraryBookCopyById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<LibraryBookCopy>(okResult.Value);
        }

        [Fact]
        public async Task GetLibraryBookCopyById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetLibraryBookCopyById(testId)).ReturnsAsync((LibraryBookCopy)null);

            // Act
            var result = await _controller.GetLibraryBookCopyById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_LibraryBookCopy_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testLibraryBookCopy = new LibraryBookCopy();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateLibraryBookCopy(It.IsAny<LibraryBookCopy>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testLibraryBookCopy);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_LibraryBookCopy_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateLibraryBookCopy_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testLibraryBookCopy = new LibraryBookCopy();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateLibraryBookCopy(It.IsAny<LibraryBookCopy>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateLibraryBookCopy(testLibraryBookCopy);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateLibraryBookCopy_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testLibraryBookCopy = new LibraryBookCopy();
            _mockRepo.Setup(repo => repo.UpdateLibraryBookCopy(It.IsAny<LibraryBookCopy>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateLibraryBookCopy(testLibraryBookCopy);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveLibraryBookCopyForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testLibraryBookCopy = new LibraryBookCopy();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveLibraryBookCopyForm(It.IsAny<LibraryBookCopy>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveLibraryBookCopyForm(testLibraryBookCopy);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveLibraryBookCopyForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveLibraryBookCopyForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveLibraryBookCopyForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testLibraryBookCopy = new LibraryBookCopy();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveLibraryBookCopyForm(It.IsAny<LibraryBookCopy>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveLibraryBookCopyForm(testLibraryBookCopy);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
