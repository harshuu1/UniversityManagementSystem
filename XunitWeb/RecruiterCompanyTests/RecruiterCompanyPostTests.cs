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
    public class RecruiterCompanyPostTests
    {
        private readonly Mock<IRecruiterCompany> _mockRepo;
        private readonly Mock<RecruiterCompanyRule> _mockRule;
        private readonly RecruiterCompanyController _controller;

        public RecruiterCompanyPostTests()
        {
            _mockRepo = new Mock<IRecruiterCompany>();
            _mockRule = new Mock<RecruiterCompanyRule>();
            _controller = new RecruiterCompanyController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_RecruiterCompany_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<RecruiterCompany> { new RecruiterCompany() };
            _mockRepo.Setup(repo => repo.GetAllRecruiterCompany()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<RecruiterCompany>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetRecruiterCompanyById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testRecruiterCompany = new RecruiterCompany();
            _mockRepo.Setup(repo => repo.GetRecruiterCompanyById(testId)).ReturnsAsync(testRecruiterCompany);

            // Act
            var result = await _controller.GetRecruiterCompanyById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<RecruiterCompany>(okResult.Value);
        }

        [Fact]
        public async Task GetRecruiterCompanyById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetRecruiterCompanyById(testId)).ReturnsAsync((RecruiterCompany)null);

            // Act
            var result = await _controller.GetRecruiterCompanyById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_RecruiterCompany_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testRecruiterCompany = new RecruiterCompany();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateRecruiterCompany(It.IsAny<RecruiterCompany>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testRecruiterCompany);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_RecruiterCompany_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateRecruiterCompany_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testRecruiterCompany = new RecruiterCompany();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateRecruiterCompany(It.IsAny<RecruiterCompany>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateRecruiterCompany(testRecruiterCompany);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateRecruiterCompany_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testRecruiterCompany = new RecruiterCompany();
            _mockRepo.Setup(repo => repo.UpdateRecruiterCompany(It.IsAny<RecruiterCompany>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateRecruiterCompany(testRecruiterCompany);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveRecruiterCompanyForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testRecruiterCompany = new RecruiterCompany();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveRecruiterCompanyForm(It.IsAny<RecruiterCompany>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveRecruiterCompanyForm(testRecruiterCompany);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveRecruiterCompanyForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveRecruiterCompanyForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveRecruiterCompanyForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testRecruiterCompany = new RecruiterCompany();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveRecruiterCompanyForm(It.IsAny<RecruiterCompany>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveRecruiterCompanyForm(testRecruiterCompany);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
