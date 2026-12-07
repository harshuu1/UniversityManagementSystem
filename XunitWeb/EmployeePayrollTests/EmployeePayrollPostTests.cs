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
    public class EmployeePayrollPostTests
    {
        private readonly Mock<IEmployeePayroll> _mockRepo;
        private readonly Mock<EmployeePayrollRule> _mockRule;
        private readonly EmployeePayrollController _controller;

        public EmployeePayrollPostTests()
        {
            _mockRepo = new Mock<IEmployeePayroll>();
            _mockRule = new Mock<EmployeePayrollRule>();
            _controller = new EmployeePayrollController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_EmployeePayroll_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<EmployeePayroll> { new EmployeePayroll() };
            _mockRepo.Setup(repo => repo.GetAllEmployeePayroll()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<EmployeePayroll>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetEmployeePayrollById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testEmployeePayroll = new EmployeePayroll();
            _mockRepo.Setup(repo => repo.GetEmployeePayrollById(testId)).ReturnsAsync(testEmployeePayroll);

            // Act
            var result = await _controller.GetEmployeePayrollById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<EmployeePayroll>(okResult.Value);
        }

        [Fact]
        public async Task GetEmployeePayrollById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetEmployeePayrollById(testId)).ReturnsAsync((EmployeePayroll)null);

            // Act
            var result = await _controller.GetEmployeePayrollById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_EmployeePayroll_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testEmployeePayroll = new EmployeePayroll();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateEmployeePayroll(It.IsAny<EmployeePayroll>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testEmployeePayroll);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_EmployeePayroll_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateEmployeePayroll_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testEmployeePayroll = new EmployeePayroll();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateEmployeePayroll(It.IsAny<EmployeePayroll>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateEmployeePayroll(testEmployeePayroll);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateEmployeePayroll_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testEmployeePayroll = new EmployeePayroll();
            _mockRepo.Setup(repo => repo.UpdateEmployeePayroll(It.IsAny<EmployeePayroll>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateEmployeePayroll(testEmployeePayroll);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveEmployeePayrollForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testEmployeePayroll = new EmployeePayroll();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveEmployeePayrollForm(It.IsAny<EmployeePayroll>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveEmployeePayrollForm(testEmployeePayroll);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveEmployeePayrollForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveEmployeePayrollForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveEmployeePayrollForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testEmployeePayroll = new EmployeePayroll();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveEmployeePayrollForm(It.IsAny<EmployeePayroll>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveEmployeePayrollForm(testEmployeePayroll);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
