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
    public class EmployeePayrollControllerTests
    {
        private readonly Mock<IEmployeePayroll> _mockRepo;
        private readonly Mock<EmployeePayrollRule> _mockRule;
        private readonly EmployeePayrollController _controller;

        public EmployeePayrollControllerTests()
        {
            _mockRepo = new Mock<IEmployeePayroll>();
            _mockRule = new Mock<EmployeePayrollRule>();
            _controller = new EmployeePayrollController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_EmployeePayroll_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<EmployeePayroll> { new EmployeePayroll() };
            _mockRepo.Setup(repo => repo.GetAllEmployeePayroll()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllEmployeePayroll(), Times.Once);
        }

        [Fact]
        public async Task GetAll_EmployeePayroll_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllEmployeePayroll()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetEmployeePayrollById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedEmployeePayroll = new EmployeePayroll { ID = testId };
            _mockRepo.Setup(repo => repo.GetEmployeePayrollById(testId)).ReturnsAsync(expectedEmployeePayroll);

            // Act
            var result = await _controller.GetEmployeePayrollById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedEmployeePayroll, okResult.Value);
        }

        [Fact]
        public async Task GetEmployeePayrollById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetEmployeePayrollById(testId)).ReturnsAsync((EmployeePayroll)null);

            // Act
            var result = await _controller.GetEmployeePayrollById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_EmployeePayroll_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newEmployeePayroll = new EmployeePayroll();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateEmployeePayroll(newEmployeePayroll)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newEmployeePayroll);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_EmployeePayroll_NullData_ReturnsBadRequest()
        {
            // Arrange
            EmployeePayroll nullEmployeePayroll = null;

            // Act
            var result = await _controller.Create(nullEmployeePayroll);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("EmployeePayroll data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveEmployeePayrollForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var employeepayroll = new EmployeePayroll();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveEmployeePayrollForm(employeepayroll)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveEmployeePayrollForm(employeepayroll);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveEmployeePayrollForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            EmployeePayroll nullEmployeePayroll = null;

            // Act
            var result = await _controller.SaveEmployeePayrollForm(nullEmployeePayroll);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveEmployeePayrollForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var employeepayroll = new EmployeePayroll();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveEmployeePayrollForm(employeepayroll)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveEmployeePayrollForm(employeepayroll);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
