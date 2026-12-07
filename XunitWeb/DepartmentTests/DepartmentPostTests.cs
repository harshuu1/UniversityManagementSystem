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
    public class DepartmentPostTests
    {
        private readonly Mock<IDepartment> _mockRepo;
        private readonly Mock<DepartmentRule> _mockRule;
        private readonly DepartmentController _controller;

        public DepartmentPostTests()
        {
            _mockRepo = new Mock<IDepartment>();
            _mockRule = new Mock<DepartmentRule>();
            _controller = new DepartmentController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_Department_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<Department> { new Department() };
            _mockRepo.Setup(repo => repo.GetAllDepartment()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<Department>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetDepartmentById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testDepartment = new Department();
            _mockRepo.Setup(repo => repo.GetDepartmentById(testId)).ReturnsAsync(testDepartment);

            // Act
            var result = await _controller.GetDepartmentById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<Department>(okResult.Value);
        }

        [Fact]
        public async Task GetDepartmentById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetDepartmentById(testId)).ReturnsAsync((Department)null);

            // Act
            var result = await _controller.GetDepartmentById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Dynamic Parent Field Tests

        [Fact]
        public async Task GetCollegeByPlantId_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testData = new List<Department> { new Department() };
            _mockRepo.Setup(repo => repo.GetCollegeByPlantId(testId)).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetCollegeByPlantId(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<Department>>(okResult.Value);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_Department_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testDepartment = new Department();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateDepartment(It.IsAny<Department>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testDepartment);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_Department_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateDepartment_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testDepartment = new Department();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateDepartment(It.IsAny<Department>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateDepartment(testDepartment);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateDepartment_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testDepartment = new Department();
            _mockRepo.Setup(repo => repo.UpdateDepartment(It.IsAny<Department>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateDepartment(testDepartment);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveDepartmentForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testDepartment = new Department();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveDepartmentForm(It.IsAny<Department>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveDepartmentForm(testDepartment);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveDepartmentForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveDepartmentForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveDepartmentForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testDepartment = new Department();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveDepartmentForm(It.IsAny<Department>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveDepartmentForm(testDepartment);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
