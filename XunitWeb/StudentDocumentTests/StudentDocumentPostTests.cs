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
    public class StudentDocumentPostTests
    {
        private readonly Mock<IStudentDocument> _mockRepo;
        private readonly Mock<StudentDocumentRule> _mockRule;
        private readonly StudentDocumentController _controller;

        public StudentDocumentPostTests()
        {
            _mockRepo = new Mock<IStudentDocument>();
            _mockRule = new Mock<StudentDocumentRule>();
            _controller = new StudentDocumentController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_StudentDocument_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<StudentDocument> { new StudentDocument() };
            _mockRepo.Setup(repo => repo.GetAllStudentDocument()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<StudentDocument>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetStudentDocumentById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testStudentDocument = new StudentDocument();
            _mockRepo.Setup(repo => repo.GetStudentDocumentById(testId)).ReturnsAsync(testStudentDocument);

            // Act
            var result = await _controller.GetStudentDocumentById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<StudentDocument>(okResult.Value);
        }

        [Fact]
        public async Task GetStudentDocumentById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetStudentDocumentById(testId)).ReturnsAsync((StudentDocument)null);

            // Act
            var result = await _controller.GetStudentDocumentById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_StudentDocument_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testStudentDocument = new StudentDocument();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateStudentDocument(It.IsAny<StudentDocument>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testStudentDocument);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_StudentDocument_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateStudentDocument_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testStudentDocument = new StudentDocument();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateStudentDocument(It.IsAny<StudentDocument>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateStudentDocument(testStudentDocument);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateStudentDocument_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testStudentDocument = new StudentDocument();
            _mockRepo.Setup(repo => repo.UpdateStudentDocument(It.IsAny<StudentDocument>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateStudentDocument(testStudentDocument);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveStudentDocumentForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testStudentDocument = new StudentDocument();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveStudentDocumentForm(It.IsAny<StudentDocument>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveStudentDocumentForm(testStudentDocument);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveStudentDocumentForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveStudentDocumentForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveStudentDocumentForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testStudentDocument = new StudentDocument();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveStudentDocumentForm(It.IsAny<StudentDocument>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveStudentDocumentForm(testStudentDocument);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
