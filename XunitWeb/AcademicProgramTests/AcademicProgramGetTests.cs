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
    public class AcademicProgramControllerTests
    {
        private readonly Mock<IAcademicProgram> _mockRepo;
        private readonly Mock<AcademicProgramRule> _mockRule;
        private readonly AcademicProgramController _controller;

        public AcademicProgramControllerTests()
        {
            _mockRepo = new Mock<IAcademicProgram>();
            _mockRule = new Mock<AcademicProgramRule>();
            _controller = new AcademicProgramController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_AcademicProgram_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<AcademicProgram> { new AcademicProgram() };
            _mockRepo.Setup(repo => repo.GetAllAcademicProgram()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllAcademicProgram(), Times.Once);
        }

        [Fact]
        public async Task GetAll_AcademicProgram_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllAcademicProgram()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetAcademicProgramById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedAcademicProgram = new AcademicProgram { ID = testId };
            _mockRepo.Setup(repo => repo.GetAcademicProgramById(testId)).ReturnsAsync(expectedAcademicProgram);

            // Act
            var result = await _controller.GetAcademicProgramById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedAcademicProgram, okResult.Value);
        }

        [Fact]
        public async Task GetAcademicProgramById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetAcademicProgramById(testId)).ReturnsAsync((AcademicProgram)null);

            // Act
            var result = await _controller.GetAcademicProgramById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_AcademicProgram_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newAcademicProgram = new AcademicProgram();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateAcademicProgram(newAcademicProgram)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newAcademicProgram);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_AcademicProgram_NullData_ReturnsBadRequest()
        {
            // Arrange
            AcademicProgram nullAcademicProgram = null;

            // Act
            var result = await _controller.Create(nullAcademicProgram);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("AcademicProgram data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveAcademicProgramForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var academicprogram = new AcademicProgram();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveAcademicProgramForm(academicprogram)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveAcademicProgramForm(academicprogram);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveAcademicProgramForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            AcademicProgram nullAcademicProgram = null;

            // Act
            var result = await _controller.SaveAcademicProgramForm(nullAcademicProgram);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveAcademicProgramForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var academicprogram = new AcademicProgram();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveAcademicProgramForm(academicprogram)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveAcademicProgramForm(academicprogram);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
