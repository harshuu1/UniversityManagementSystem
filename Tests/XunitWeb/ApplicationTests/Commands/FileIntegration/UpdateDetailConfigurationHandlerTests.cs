//using Application.Modules.FileIntegration.Commands;
//using DTOs.FileIntegrations;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Commands.FileIntegration;

//public class UpdateDetailConfigurationCommandTests : BaseTest
//{
//    private readonly IMediator _mediator;

//    public UpdateDetailConfigurationCommandTests()
//    {
//        _mediator = Services.GetRequiredService<IMediator>();
//    }

//    [Fact]
//    public async Task Handle_ShouldUpdateDetail_WhenValidDataProvided()
//    {


//        // Arrange – update DTO
//        var updateDto = new CreateDetailDTO
//        {
//            ID = 34,
//            HeaderConfigurationID = 21,
//            FileFieldName = "UpdatedField",
//            FieldDefinitionID = 2,
//            QueryFieldName = "UpdatedField"
//        };

//        // Act
//        var result = await _mediator.Send(
//            new UpdateDetailConfigurationCommand(updateDto));

//        // Assert
//        Assert.True(result > 0);
//    }
//    [Fact]
//    public async Task Handle_ShouldThrowException_WhenDuplicateMappingExists()
//    {

//        // Try to update to duplicate mapping
//        var updateDto = new CreateDetailDTO
//        {
//            ID = 22,
//            HeaderConfigurationID = 35,
//            FileFieldName = "DuplicateField",
//            FieldDefinitionID = 1
//        };

//        await Assert.ThrowsAsync<ApplicationException>(() =>
//            _mediator.Send(new UpdateDetailConfigurationCommand(updateDto)));
//    }
//    [Fact]
//    public async Task Handle_ShouldThrowException_WhenIdIsMissing()
//    {
//        var updateDto = new CreateDetailDTO
//        {
//            ID = 0,
//            HeaderConfigurationID = 1,
//            FileFieldName = "InvalidUpdate"
//        };

//        await Assert.ThrowsAsync<ArgumentException>(() =>
//            _mediator.Send(new UpdateDetailConfigurationCommand(updateDto)));
//    }
//}