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
    public class FacultyMemberPostTests
    {
        private readonly Mock<IFacultyMember> _mockRepo;
        private readonly Mock<FacultyMemberRule> _mockRule;
        private readonly FacultyMemberController _controller;

        public FacultyMemberPostTests()
        {
            _mockRepo = new Mock<IFacultyMember>();
            _mockRule = new Mock<FacultyMemberRule>();
            _controller = new FacultyMemberController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_FacultyMember_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<FacultyMember> { new FacultyMember() };
            _mockRepo.Setup(repo => repo.GetAllFacultyMember()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<FacultyMember>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetFacultyMemberById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testFacultyMember = new FacultyMember();
            _mockRepo.Setup(repo => repo.GetFacultyMemberById(testId)).ReturnsAsync(testFacultyMember);

            // Act
            var result = await _controller.GetFacultyMemberById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<FacultyMember>(okResult.Value);
        }

        [Fact]
        public async Task GetFacultyMemberById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetFacultyMemberById(testId)).ReturnsAsync((FacultyMember)null);

            // Act
            var result = await _controller.GetFacultyMemberById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_FacultyMember_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testFacultyMember = new FacultyMember();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateFacultyMember(It.IsAny<FacultyMember>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testFacultyMember);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_FacultyMember_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateFacultyMember_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testFacultyMember = new FacultyMember();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateFacultyMember(It.IsAny<FacultyMember>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateFacultyMember(testFacultyMember);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateFacultyMember_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testFacultyMember = new FacultyMember();
            _mockRepo.Setup(repo => repo.UpdateFacultyMember(It.IsAny<FacultyMember>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateFacultyMember(testFacultyMember);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveFacultyMemberForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testFacultyMember = new FacultyMember();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveFacultyMemberForm(It.IsAny<FacultyMember>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveFacultyMemberForm(testFacultyMember);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveFacultyMemberForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveFacultyMemberForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveFacultyMemberForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testFacultyMember = new FacultyMember();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveFacultyMemberForm(It.IsAny<FacultyMember>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveFacultyMemberForm(testFacultyMember);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
