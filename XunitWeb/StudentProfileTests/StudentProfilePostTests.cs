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
    public class StudentProfilePostTests
    {
        private readonly Mock<IStudentProfile> _mockRepo;
        private readonly Mock<StudentProfileRule> _mockRule;
        private readonly StudentProfileController _controller;

        public StudentProfilePostTests()
        {
            _mockRepo = new Mock<IStudentProfile>();
            _mockRule = new Mock<StudentProfileRule>();
            _controller = new StudentProfileController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_StudentProfile_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<StudentProfile> { new StudentProfile() };
            _mockRepo.Setup(repo => repo.GetAllStudentProfile()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<StudentProfile>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetStudentProfileById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testStudentProfile = new StudentProfile();
            _mockRepo.Setup(repo => repo.GetStudentProfileById(testId)).ReturnsAsync(testStudentProfile);

            // Act
            var result = await _controller.GetStudentProfileById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<StudentProfile>(okResult.Value);
        }

        [Fact]
        public async Task GetStudentProfileById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetStudentProfileById(testId)).ReturnsAsync((StudentProfile)null);

            // Act
            var result = await _controller.GetStudentProfileById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Dynamic Parent Field Tests

        [Fact]
        public async Task GetDepartmentByPlantId_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testData = new List<StudentProfile> { new StudentProfile() };
            _mockRepo.Setup(repo => repo.GetDepartmentByPlantId(testId)).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetDepartmentByPlantId(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<StudentProfile>>(okResult.Value);
        }

        [Fact]
        public async Task GetAcademicProgramByDepartmentId_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testData = new List<StudentProfile> { new StudentProfile() };
            _mockRepo.Setup(repo => repo.GetAcademicProgramByDepartmentId(testId)).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAcademicProgramByDepartmentId(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<StudentProfile>>(okResult.Value);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_StudentProfile_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testStudentProfile = new StudentProfile();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateStudentProfile(It.IsAny<StudentProfile>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testStudentProfile);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_StudentProfile_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateStudentProfile_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testStudentProfile = new StudentProfile();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateStudentProfile(It.IsAny<StudentProfile>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateStudentProfile(testStudentProfile);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateStudentProfile_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testStudentProfile = new StudentProfile();
            _mockRepo.Setup(repo => repo.UpdateStudentProfile(It.IsAny<StudentProfile>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateStudentProfile(testStudentProfile);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveStudentProfileForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testStudentProfile = new StudentProfile();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveStudentProfileForm(It.IsAny<StudentProfile>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveStudentProfileForm(testStudentProfile);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveStudentProfileForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveStudentProfileForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveStudentProfileForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testStudentProfile = new StudentProfile();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveStudentProfileForm(It.IsAny<StudentProfile>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveStudentProfileForm(testStudentProfile);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
