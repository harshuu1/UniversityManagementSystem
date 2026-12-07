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
    public class DepartmentControllerTests
    {
        private readonly Mock<IDepartment> _mockRepo;
        private readonly Mock<DepartmentRule> _mockRule;
        private readonly DepartmentController _controller;

        public DepartmentControllerTests()
        {
            _mockRepo = new Mock<IDepartment>();
            _mockRule = new Mock<DepartmentRule>();
            _controller = new DepartmentController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_Department_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<Department> { new Department() };
            _mockRepo.Setup(repo => repo.GetAllDepartment()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllDepartment(), Times.Once);
        }

        [Fact]
        public async Task GetAll_Department_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllDepartment()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetDepartmentById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedDepartment = new Department { ID = testId };
            _mockRepo.Setup(repo => repo.GetDepartmentById(testId)).ReturnsAsync(expectedDepartment);

            // Act
            var result = await _controller.GetDepartmentById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedDepartment, okResult.Value);
        }

        [Fact]
        public async Task GetDepartmentById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetDepartmentById(testId)).ReturnsAsync((Department)null);

            // Act
            var result = await _controller.GetDepartmentById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetCollegeByPlantId_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedData = new List<College> { new College() };
            _mockRepo.Setup(repo => repo.GetCollegeByPlantId(testId)).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetCollegeByPlantId(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
        }

        [Fact]
        public async Task Create_Department_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newDepartment = new Department();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateDepartment(newDepartment)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newDepartment);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_Department_NullData_ReturnsBadRequest()
        {
            // Arrange
            Department nullDepartment = null;

            // Act
            var result = await _controller.Create(nullDepartment);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("Department data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveDepartmentForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var department = new Department();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveDepartmentForm(department)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveDepartmentForm(department);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveDepartmentForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            Department nullDepartment = null;

            // Act
            var result = await _controller.SaveDepartmentForm(nullDepartment);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveDepartmentForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var department = new Department();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveDepartmentForm(department)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveDepartmentForm(department);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
