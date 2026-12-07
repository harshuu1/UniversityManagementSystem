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
    public class LibraryCirculationPostTests
    {
        private readonly Mock<ILibraryCirculation> _mockRepo;
        private readonly Mock<LibraryCirculationRule> _mockRule;
        private readonly LibraryCirculationController _controller;

        public LibraryCirculationPostTests()
        {
            _mockRepo = new Mock<ILibraryCirculation>();
            _mockRule = new Mock<LibraryCirculationRule>();
            _controller = new LibraryCirculationController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_LibraryCirculation_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<LibraryCirculation> { new LibraryCirculation() };
            _mockRepo.Setup(repo => repo.GetAllLibraryCirculation()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<LibraryCirculation>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetLibraryCirculationById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testLibraryCirculation = new LibraryCirculation();
            _mockRepo.Setup(repo => repo.GetLibraryCirculationById(testId)).ReturnsAsync(testLibraryCirculation);

            // Act
            var result = await _controller.GetLibraryCirculationById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<LibraryCirculation>(okResult.Value);
        }

        [Fact]
        public async Task GetLibraryCirculationById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetLibraryCirculationById(testId)).ReturnsAsync((LibraryCirculation)null);

            // Act
            var result = await _controller.GetLibraryCirculationById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Dynamic Parent Field Tests

        [Fact]
        public async Task GetLibraryBookCopyByLibraryBookId_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testData = new List<LibraryCirculation> { new LibraryCirculation() };
            _mockRepo.Setup(repo => repo.GetLibraryBookCopyByLibraryBookId(testId)).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetLibraryBookCopyByLibraryBookId(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<LibraryCirculation>>(okResult.Value);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_LibraryCirculation_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testLibraryCirculation = new LibraryCirculation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateLibraryCirculation(It.IsAny<LibraryCirculation>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testLibraryCirculation);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_LibraryCirculation_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateLibraryCirculation_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testLibraryCirculation = new LibraryCirculation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateLibraryCirculation(It.IsAny<LibraryCirculation>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateLibraryCirculation(testLibraryCirculation);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateLibraryCirculation_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testLibraryCirculation = new LibraryCirculation();
            _mockRepo.Setup(repo => repo.UpdateLibraryCirculation(It.IsAny<LibraryCirculation>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateLibraryCirculation(testLibraryCirculation);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveLibraryCirculationForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testLibraryCirculation = new LibraryCirculation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveLibraryCirculationForm(It.IsAny<LibraryCirculation>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveLibraryCirculationForm(testLibraryCirculation);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveLibraryCirculationForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveLibraryCirculationForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveLibraryCirculationForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testLibraryCirculation = new LibraryCirculation();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveLibraryCirculationForm(It.IsAny<LibraryCirculation>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveLibraryCirculationForm(testLibraryCirculation);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
