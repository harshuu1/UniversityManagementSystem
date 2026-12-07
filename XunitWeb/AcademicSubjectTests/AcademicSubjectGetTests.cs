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
    public class AcademicSubjectControllerTests
    {
        private readonly Mock<IAcademicSubject> _mockRepo;
        private readonly Mock<AcademicSubjectRule> _mockRule;
        private readonly AcademicSubjectController _controller;

        public AcademicSubjectControllerTests()
        {
            _mockRepo = new Mock<IAcademicSubject>();
            _mockRule = new Mock<AcademicSubjectRule>();
            _controller = new AcademicSubjectController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_AcademicSubject_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<AcademicSubject> { new AcademicSubject() };
            _mockRepo.Setup(repo => repo.GetAllAcademicSubject()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllAcademicSubject(), Times.Once);
        }

        [Fact]
        public async Task GetAll_AcademicSubject_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllAcademicSubject()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetAcademicSubjectById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedAcademicSubject = new AcademicSubject { ID = testId };
            _mockRepo.Setup(repo => repo.GetAcademicSubjectById(testId)).ReturnsAsync(expectedAcademicSubject);

            // Act
            var result = await _controller.GetAcademicSubjectById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedAcademicSubject, okResult.Value);
        }

        [Fact]
        public async Task GetAcademicSubjectById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetAcademicSubjectById(testId)).ReturnsAsync((AcademicSubject)null);

            // Act
            var result = await _controller.GetAcademicSubjectById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_AcademicSubject_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newAcademicSubject = new AcademicSubject();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateAcademicSubject(newAcademicSubject)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newAcademicSubject);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_AcademicSubject_NullData_ReturnsBadRequest()
        {
            // Arrange
            AcademicSubject nullAcademicSubject = null;

            // Act
            var result = await _controller.Create(nullAcademicSubject);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("AcademicSubject data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveAcademicSubjectForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var academicsubject = new AcademicSubject();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveAcademicSubjectForm(academicsubject)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveAcademicSubjectForm(academicsubject);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveAcademicSubjectForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            AcademicSubject nullAcademicSubject = null;

            // Act
            var result = await _controller.SaveAcademicSubjectForm(nullAcademicSubject);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveAcademicSubjectForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var academicsubject = new AcademicSubject();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveAcademicSubjectForm(academicsubject)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveAcademicSubjectForm(academicsubject);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
