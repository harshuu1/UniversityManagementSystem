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
    public class DisciplinaryCasePostTests
    {
        private readonly Mock<IDisciplinaryCase> _mockRepo;
        private readonly Mock<DisciplinaryCaseRule> _mockRule;
        private readonly DisciplinaryCaseController _controller;

        public DisciplinaryCasePostTests()
        {
            _mockRepo = new Mock<IDisciplinaryCase>();
            _mockRule = new Mock<DisciplinaryCaseRule>();
            _controller = new DisciplinaryCaseController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_DisciplinaryCase_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<DisciplinaryCase> { new DisciplinaryCase() };
            _mockRepo.Setup(repo => repo.GetAllDisciplinaryCase()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<DisciplinaryCase>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetDisciplinaryCaseById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testDisciplinaryCase = new DisciplinaryCase();
            _mockRepo.Setup(repo => repo.GetDisciplinaryCaseById(testId)).ReturnsAsync(testDisciplinaryCase);

            // Act
            var result = await _controller.GetDisciplinaryCaseById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<DisciplinaryCase>(okResult.Value);
        }

        [Fact]
        public async Task GetDisciplinaryCaseById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetDisciplinaryCaseById(testId)).ReturnsAsync((DisciplinaryCase)null);

            // Act
            var result = await _controller.GetDisciplinaryCaseById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_DisciplinaryCase_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testDisciplinaryCase = new DisciplinaryCase();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateDisciplinaryCase(It.IsAny<DisciplinaryCase>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testDisciplinaryCase);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_DisciplinaryCase_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateDisciplinaryCase_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testDisciplinaryCase = new DisciplinaryCase();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateDisciplinaryCase(It.IsAny<DisciplinaryCase>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateDisciplinaryCase(testDisciplinaryCase);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateDisciplinaryCase_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testDisciplinaryCase = new DisciplinaryCase();
            _mockRepo.Setup(repo => repo.UpdateDisciplinaryCase(It.IsAny<DisciplinaryCase>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateDisciplinaryCase(testDisciplinaryCase);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveDisciplinaryCaseForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testDisciplinaryCase = new DisciplinaryCase();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveDisciplinaryCaseForm(It.IsAny<DisciplinaryCase>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveDisciplinaryCaseForm(testDisciplinaryCase);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveDisciplinaryCaseForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveDisciplinaryCaseForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveDisciplinaryCaseForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testDisciplinaryCase = new DisciplinaryCase();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveDisciplinaryCaseForm(It.IsAny<DisciplinaryCase>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveDisciplinaryCaseForm(testDisciplinaryCase);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
