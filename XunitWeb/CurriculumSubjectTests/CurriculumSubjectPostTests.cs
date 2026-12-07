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
    public class CurriculumSubjectPostTests
    {
        private readonly Mock<ICurriculumSubject> _mockRepo;
        private readonly Mock<CurriculumSubjectRule> _mockRule;
        private readonly CurriculumSubjectController _controller;

        public CurriculumSubjectPostTests()
        {
            _mockRepo = new Mock<ICurriculumSubject>();
            _mockRule = new Mock<CurriculumSubjectRule>();
            _controller = new CurriculumSubjectController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_CurriculumSubject_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<CurriculumSubject> { new CurriculumSubject() };
            _mockRepo.Setup(repo => repo.GetAllCurriculumSubject()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<CurriculumSubject>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetCurriculumSubjectById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testCurriculumSubject = new CurriculumSubject();
            _mockRepo.Setup(repo => repo.GetCurriculumSubjectById(testId)).ReturnsAsync(testCurriculumSubject);

            // Act
            var result = await _controller.GetCurriculumSubjectById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<CurriculumSubject>(okResult.Value);
        }

        [Fact]
        public async Task GetCurriculumSubjectById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetCurriculumSubjectById(testId)).ReturnsAsync((CurriculumSubject)null);

            // Act
            var result = await _controller.GetCurriculumSubjectById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region GetCurriculumSubjectByCurriculumId Tests

        [Fact]
        public async Task GetCurriculumSubjectByCurriculumId_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            int skip = 0;
            int take = 10;
            var testData = new List<CurriculumSubject> { new CurriculumSubject() };
            var pagedResult = new PagedResult<CurriculumSubject> { Data = testData, TotalCount = testData.Count };
            _mockRepo.Setup(repo => repo.GetCurriculumSubjectByCurriculumId(testId, skip, take)).ReturnsAsync(pagedResult);

            // Act
            var result = await _controller.GetCurriculumSubjectByCurriculumId(testId, skip, take);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<PagedResult<CurriculumSubject>>(okResult.Value);
            var returnValue = okResult.Value as PagedResult<CurriculumSubject>;
            Assert.NotNull(returnValue);
            Assert.True(returnValue.TotalCount > 0);
        }

        [Fact]
        public async Task GetCurriculumSubjectByCurriculumId_WithInvalidId_ReturnsNotFound()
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

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_CurriculumSubject_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testCurriculumSubject = new CurriculumSubject();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateCurriculumSubject(It.IsAny<CurriculumSubject>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testCurriculumSubject);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_CurriculumSubject_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateCurriculumSubject_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testCurriculumSubject = new CurriculumSubject();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateCurriculumSubject(It.IsAny<CurriculumSubject>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateCurriculumSubject(testCurriculumSubject);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateCurriculumSubject_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testCurriculumSubject = new CurriculumSubject();
            _mockRepo.Setup(repo => repo.UpdateCurriculumSubject(It.IsAny<CurriculumSubject>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateCurriculumSubject(testCurriculumSubject);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveCurriculumSubjectForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testCurriculumSubject = new CurriculumSubject();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveCurriculumSubjectForm(It.IsAny<CurriculumSubject>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveCurriculumSubjectForm(testCurriculumSubject);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveCurriculumSubjectForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveCurriculumSubjectForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveCurriculumSubjectForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testCurriculumSubject = new CurriculumSubject();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveCurriculumSubjectForm(It.IsAny<CurriculumSubject>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveCurriculumSubjectForm(testCurriculumSubject);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}
