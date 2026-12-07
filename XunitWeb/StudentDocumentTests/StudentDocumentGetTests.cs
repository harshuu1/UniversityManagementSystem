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
    public class StudentDocumentControllerTests
    {
        private readonly Mock<IStudentDocument> _mockRepo;
        private readonly Mock<StudentDocumentRule> _mockRule;
        private readonly StudentDocumentController _controller;

        public StudentDocumentControllerTests()
        {
            _mockRepo = new Mock<IStudentDocument>();
            _mockRule = new Mock<StudentDocumentRule>();
            _controller = new StudentDocumentController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_StudentDocument_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<StudentDocument> { new StudentDocument() };
            _mockRepo.Setup(repo => repo.GetAllStudentDocument()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllStudentDocument(), Times.Once);
        }

        [Fact]
        public async Task GetAll_StudentDocument_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllStudentDocument()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetStudentDocumentById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedStudentDocument = new StudentDocument { ID = testId };
            _mockRepo.Setup(repo => repo.GetStudentDocumentById(testId)).ReturnsAsync(expectedStudentDocument);

            // Act
            var result = await _controller.GetStudentDocumentById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedStudentDocument, okResult.Value);
        }

        [Fact]
        public async Task GetStudentDocumentById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetStudentDocumentById(testId)).ReturnsAsync((StudentDocument)null);

            // Act
            var result = await _controller.GetStudentDocumentById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_StudentDocument_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newStudentDocument = new StudentDocument();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateStudentDocument(newStudentDocument)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newStudentDocument);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_StudentDocument_NullData_ReturnsBadRequest()
        {
            // Arrange
            StudentDocument nullStudentDocument = null;

            // Act
            var result = await _controller.Create(nullStudentDocument);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("StudentDocument data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveStudentDocumentForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var studentdocument = new StudentDocument();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveStudentDocumentForm(studentdocument)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveStudentDocumentForm(studentdocument);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveStudentDocumentForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            StudentDocument nullStudentDocument = null;

            // Act
            var result = await _controller.SaveStudentDocumentForm(nullStudentDocument);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveStudentDocumentForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var studentdocument = new StudentDocument();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveStudentDocumentForm(studentdocument)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveStudentDocumentForm(studentdocument);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
