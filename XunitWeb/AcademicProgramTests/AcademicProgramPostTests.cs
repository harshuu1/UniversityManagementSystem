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
    public class AcademicProgramPostTests
    {
        private readonly Mock<IAcademicProgram> _mockRepo;
        private readonly Mock<AcademicProgramRule> _mockRule;
        private readonly AcademicProgramController _controller;

        public AcademicProgramPostTests()
        {
            _mockRepo = new Mock<IAcademicProgram>();
            _mockRule = new Mock<AcademicProgramRule>();
            _controller = new AcademicProgramController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_AcademicProgram_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<AcademicProgram> { new AcademicProgram() };
            _mockRepo.Setup(repo => repo.GetAllAcademicProgram()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<AcademicProgram>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetAcademicProgramById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testAcademicProgram = new AcademicProgram();
            _mockRepo.Setup(repo => repo.GetAcademicProgramById(testId)).ReturnsAsync(testAcademicProgram);

            // Act
            var result = await _controller.GetAcademicProgramById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<AcademicProgram>(okResult.Value);
        }

        [Fact]
        public async Task GetAcademicProgramById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetAcademicProgramById(testId)).ReturnsAsync((AcademicProgram)null);

            // Act
            var result = await _controller.GetAcademicProgramById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_AcademicProgram_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testAcademicProgram = new AcademicProgram();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateAcademicProgram(It.IsAny<AcademicProgram>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testAcademicProgram);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_AcademicProgram_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateAcademicProgram_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testAcademicProgram = new AcademicProgram();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateAcademicProgram(It.IsAny<AcademicProgram>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateAcademicProgram(testAcademicProgram);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateAcademicProgram_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testAcademicProgram = new AcademicProgram();
            _mockRepo.Setup(repo => repo.UpdateAcademicProgram(It.IsAny<AcademicProgram>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateAcademicProgram(testAcademicProgram);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveAcademicProgramForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testAcademicProgram = new AcademicProgram();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveAcademicProgramForm(It.IsAny<AcademicProgram>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveAcademicProgramForm(testAcademicProgram);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveAcademicProgramForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveAcademicProgramForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveAcademicProgramForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testAcademicProgram = new AcademicProgram();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveAcademicProgramForm(It.IsAny<AcademicProgram>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveAcademicProgramForm(testAcademicProgram);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
