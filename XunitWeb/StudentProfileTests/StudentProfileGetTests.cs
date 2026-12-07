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
    public class StudentProfileControllerTests
    {
        private readonly Mock<IStudentProfile> _mockRepo;
        private readonly Mock<StudentProfileRule> _mockRule;
        private readonly StudentProfileController _controller;

        public StudentProfileControllerTests()
        {
            _mockRepo = new Mock<IStudentProfile>();
            _mockRule = new Mock<StudentProfileRule>();
            _controller = new StudentProfileController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_StudentProfile_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<StudentProfile> { new StudentProfile() };
            _mockRepo.Setup(repo => repo.GetAllStudentProfile()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllStudentProfile(), Times.Once);
        }

        [Fact]
        public async Task GetAll_StudentProfile_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllStudentProfile()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetStudentProfileById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedStudentProfile = new StudentProfile { ID = testId };
            _mockRepo.Setup(repo => repo.GetStudentProfileById(testId)).ReturnsAsync(expectedStudentProfile);

            // Act
            var result = await _controller.GetStudentProfileById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedStudentProfile, okResult.Value);
        }

        [Fact]
        public async Task GetStudentProfileById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetStudentProfileById(testId)).ReturnsAsync((StudentProfile)null);

            // Act
            var result = await _controller.GetStudentProfileById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetDepartmentByPlantId_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedData = new List<Department> { new Department() };
            _mockRepo.Setup(repo => repo.GetDepartmentByPlantId(testId)).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetDepartmentByPlantId(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
        }

        [Fact]
        public async Task GetAcademicProgramByDepartmentId_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedData = new List<AcademicProgram> { new AcademicProgram() };
            _mockRepo.Setup(repo => repo.GetAcademicProgramByDepartmentId(testId)).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAcademicProgramByDepartmentId(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
        }

        [Fact]
        public async Task Create_StudentProfile_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newStudentProfile = new StudentProfile();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateStudentProfile(newStudentProfile)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newStudentProfile);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_StudentProfile_NullData_ReturnsBadRequest()
        {
            // Arrange
            StudentProfile nullStudentProfile = null;

            // Act
            var result = await _controller.Create(nullStudentProfile);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("StudentProfile data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveStudentProfileForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var studentprofile = new StudentProfile();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveStudentProfileForm(studentprofile)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveStudentProfileForm(studentprofile);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveStudentProfileForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            StudentProfile nullStudentProfile = null;

            // Act
            var result = await _controller.SaveStudentProfileForm(nullStudentProfile);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveStudentProfileForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var studentprofile = new StudentProfile();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveStudentProfileForm(studentprofile)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveStudentProfileForm(studentprofile);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
