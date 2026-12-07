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
    public class CurriculumSubjectControllerTests
    {
        private readonly Mock<ICurriculumSubject> _mockRepo;
        private readonly Mock<CurriculumSubjectRule> _mockRule;
        private readonly CurriculumSubjectController _controller;

        public CurriculumSubjectControllerTests()
        {
            _mockRepo = new Mock<ICurriculumSubject>();
            _mockRule = new Mock<CurriculumSubjectRule>();
            _controller = new CurriculumSubjectController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_CurriculumSubject_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<CurriculumSubject> { new CurriculumSubject() };
            _mockRepo.Setup(repo => repo.GetAllCurriculumSubject()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllCurriculumSubject(), Times.Once);
        }

        [Fact]
        public async Task GetAll_CurriculumSubject_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllCurriculumSubject()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetCurriculumSubjectById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedCurriculumSubject = new CurriculumSubject { ID = testId };
            _mockRepo.Setup(repo => repo.GetCurriculumSubjectById(testId)).ReturnsAsync(expectedCurriculumSubject);

            // Act
            var result = await _controller.GetCurriculumSubjectById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedCurriculumSubject, okResult.Value);
        }

        [Fact]
        public async Task GetCurriculumSubjectById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetCurriculumSubjectById(testId)).ReturnsAsync((CurriculumSubject)null);

            // Act
            var result = await _controller.GetCurriculumSubjectById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetCurriculumSubjectByCurriculumId_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            int skip = 0;
            int take = 10;
            var expectedData = new List<CurriculumSubject> { new CurriculumSubject() };
            var pagedResult = new PagedResult<CurriculumSubject> { Data = expectedData, TotalCount = expectedData.Count };
            _mockRepo.Setup(repo => repo.GetCurriculumSubjectByCurriculumId(testId, skip, take)).ReturnsAsync(pagedResult);

            // Act
            var result = await _controller.GetCurriculumSubjectByCurriculumId(testId, skip, take);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<PagedResult<CurriculumSubject>>(okResult.Value);
            Assert.Equal(expectedData, returnValue.Data);
            Assert.True(returnValue.TotalCount > 0);
        }

        [Fact]
        public async Task GetCurriculumSubjectByCurriculumId_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            int skip = 0;
            int take = 10;
            _mockRepo.Setup(repo => repo.GetCurriculumSubjectByCurriculumId(testId, skip, take)).ReturnsAsync((PagedResult<CurriculumSubject>)null);

            // Act
            var result = await _controller.GetCurriculumSubjectByCurriculumId(testId, skip, take);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_CurriculumSubject_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newCurriculumSubject = new CurriculumSubject();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateCurriculumSubject(newCurriculumSubject)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newCurriculumSubject);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_CurriculumSubject_NullData_ReturnsBadRequest()
        {
            // Arrange
            CurriculumSubject nullCurriculumSubject = null;

            // Act
            var result = await _controller.Create(nullCurriculumSubject);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("CurriculumSubject data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveCurriculumSubjectForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var curriculumsubject = new CurriculumSubject();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveCurriculumSubjectForm(curriculumsubject)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveCurriculumSubjectForm(curriculumsubject);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveCurriculumSubjectForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            CurriculumSubject nullCurriculumSubject = null;

            // Act
            var result = await _controller.SaveCurriculumSubjectForm(nullCurriculumSubject);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveCurriculumSubjectForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var curriculumsubject = new CurriculumSubject();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveCurriculumSubjectForm(curriculumsubject)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveCurriculumSubjectForm(curriculumsubject);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}
