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
    public class AcademicSubjectPostTests
    {
        private readonly Mock<IAcademicSubject> _mockRepo;
        private readonly Mock<AcademicSubjectRule> _mockRule;
        private readonly AcademicSubjectController _controller;

        public AcademicSubjectPostTests()
        {
            _mockRepo = new Mock<IAcademicSubject>();
            _mockRule = new Mock<AcademicSubjectRule>();
            _controller = new AcademicSubjectController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_AcademicSubject_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<AcademicSubject> { new AcademicSubject() };
            _mockRepo.Setup(repo => repo.GetAllAcademicSubject()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<AcademicSubject>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetAcademicSubjectById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testAcademicSubject = new AcademicSubject();
            _mockRepo.Setup(repo => repo.GetAcademicSubjectById(testId)).ReturnsAsync(testAcademicSubject);

            // Act
            var result = await _controller.GetAcademicSubjectById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<AcademicSubject>(okResult.Value);
        }

        [Fact]
        public async Task GetAcademicSubjectById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetAcademicSubjectById(testId)).ReturnsAsync((AcademicSubject)null);

            // Act
            var result = await _controller.GetAcademicSubjectById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_AcademicSubject_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testAcademicSubject = new AcademicSubject();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateAcademicSubject(It.IsAny<AcademicSubject>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testAcademicSubject);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_AcademicSubject_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateAcademicSubject_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testAcademicSubject = new AcademicSubject();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateAcademicSubject(It.IsAny<AcademicSubject>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateAcademicSubject(testAcademicSubject);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateAcademicSubject_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testAcademicSubject = new AcademicSubject();
            _mockRepo.Setup(repo => repo.UpdateAcademicSubject(It.IsAny<AcademicSubject>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateAcademicSubject(testAcademicSubject);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveAcademicSubjectForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testAcademicSubject = new AcademicSubject();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveAcademicSubjectForm(It.IsAny<AcademicSubject>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveAcademicSubjectForm(testAcademicSubject);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveAcademicSubjectForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveAcademicSubjectForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveAcademicSubjectForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testAcademicSubject = new AcademicSubject();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveAcademicSubjectForm(It.IsAny<AcademicSubject>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveAcademicSubjectForm(testAcademicSubject);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
