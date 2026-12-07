//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPushIntegration.Commands.RestPushIntegrationCommand;

//public class DeleteDetailConfigurationHandlerTests : BaseTest
//{
//    private readonly IMediator _mediator;

//    public DeleteDetailConfigurationHandlerTests()
//    {
//        _mediator = Services.GetRequiredService<IMediator>();
//    }

//    [Fact]
//    public async Task DetailConfiguration_CanBeDeleted()
//    {
//        int existingDetailConfigId = 1024;
        
//        var command = new DeleteDetailConfigurationCommand(existingDetailConfigId);

//        // Act
//        bool result = await _mediator.Send(command);

//        // Assert
//        Assert.True(result);
//    }
//    [Fact]
//    public async Task DetailConfiguration_ReturnFalse_WhenIdIsInvalid()
//    {
//        // Arrange
//        var mediator = Services.GetRequiredService<IMediator>();

//        var command = new DeleteDetailConfigurationCommand(0);

//        // Act & Assert
//        var ex = await Assert.ThrowsAsync<ApplicationException>(() =>
//            mediator.Send(command));

//        Assert.Equal("Invalid ID provided.", ex.Message);
//    }

//    [Fact]
//    public async Task DetailConfiguration_CanClear_WhenSingleRecordExists()
//    {
//        var mediator = Services.GetRequiredService<IMediator>();

//        int singleRecordId = 2020; // Only one record for HeaderID and DetailEntityId

//        var command = new DeleteDetailConfigurationCommand(singleRecordId);

//        var result = await mediator.Send(command);

//        Assert.True(result);
//    }

//    [Fact]
//    public async Task DetailConfiguration_CanDeleted_WhenMultipleRecordsExist()
//    {
//        var mediator = Services.GetRequiredService<IMediator>();

//        int multiRecordId = 2021; // HeaderID and DetailEntityId has more than 1 record

//        var command = new DeleteDetailConfigurationCommand(multiRecordId);

//        var result = await mediator.Send(command);

//        Assert.True(result);
//    }


//}