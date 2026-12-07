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
    public class AdmissionApplicationPostTests
    {
        private readonly Mock<IAdmissionApplication> _mockRepo;
        private readonly Mock<AdmissionApplicationRule> _mockRule;
        private readonly AdmissionApplicationController _controller;

        public AdmissionApplicationPostTests()
        {
            _mockRepo = new Mock<IAdmissionApplication>();
            _mockRule = new Mock<AdmissionApplicationRule>();
            _controller = new AdmissionApplicationController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_AdmissionApplication_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<AdmissionApplication> { new AdmissionApplication() };
            _mockRepo.Setup(repo => repo.GetAllAdmissionApplication()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<AdmissionApplication>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetAdmissionApplicationById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testAdmissionApplication = new AdmissionApplication();
            _mockRepo.Setup(repo => repo.GetAdmissionApplicationById(testId)).ReturnsAsync(testAdmissionApplication);

            // Act
            var result = await _controller.GetAdmissionApplicationById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<AdmissionApplication>(okResult.Value);
        }

        [Fact]
        public async Task GetAdmissionApplicationById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetAdmissionApplicationById(testId)).ReturnsAsync((AdmissionApplication)null);

            // Act
            var result = await _controller.GetAdmissionApplicationById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Dynamic Parent Field Tests

        [Fact]
        public async Task GetAdmissionSessionByPlantId_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testData = new List<AdmissionApplication> { new AdmissionApplication() };
            _mockRepo.Setup(repo => repo.GetAdmissionSessionByPlantId(testId)).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAdmissionSessionByPlantId(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<AdmissionApplication>>(okResult.Value);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_AdmissionApplication_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testAdmissionApplication = new AdmissionApplication();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateAdmissionApplication(It.IsAny<AdmissionApplication>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testAdmissionApplication);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_AdmissionApplication_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateAdmissionApplication_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testAdmissionApplication = new AdmissionApplication();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateAdmissionApplication(It.IsAny<AdmissionApplication>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateAdmissionApplication(testAdmissionApplication);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateAdmissionApplication_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testAdmissionApplication = new AdmissionApplication();
            _mockRepo.Setup(repo => repo.UpdateAdmissionApplication(It.IsAny<AdmissionApplication>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateAdmissionApplication(testAdmissionApplication);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveAdmissionApplicationForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testAdmissionApplication = new AdmissionApplication();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveAdmissionApplicationForm(It.IsAny<AdmissionApplication>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveAdmissionApplicationForm(testAdmissionApplication);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveAdmissionApplicationForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveAdmissionApplicationForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveAdmissionApplicationForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testAdmissionApplication = new AdmissionApplication();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveAdmissionApplicationForm(It.IsAny<AdmissionApplication>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveAdmissionApplicationForm(testAdmissionApplication);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
