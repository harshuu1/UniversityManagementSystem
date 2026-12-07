//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPushIntegration.Commands.RestPushIntegrationCommand;

//public class DeleteDetailConfigurationByHeaderHandlerTests :BaseTest
//{

//    private readonly IMediator _mediator;

//    public DeleteDetailConfigurationByHeaderHandlerTests()
//    {
//        _mediator = Services.GetRequiredService<IMediator>();
//    }
//    [Fact]
//    public async Task DetailConfiguration_CanBeDeleted_ByHeaderId()
//    {
//        // Arrange
//        int headerId = 2005; 

//        var command = new DeleteDetailConfigurationByHeaderCommand(headerId);

//        // Act
//        var result = await _mediator.Send(command);

//        // Assert
//        Assert.True(result);
//    }
//    [Fact]
//    public async Task DetailConfiguration_ReturnFalse_WhenHeaderIdIsInvalid()
//    {
//        // Arrange
//        var command = new DeleteDetailConfigurationByHeaderCommand(0);

//        // Act & Assert
//        await Assert.ThrowsAsync<ApplicationException>(() =>
//            _mediator.Send(command)
//        );
//    }
//    [Fact]
//    public async Task DetailConfiguration_ReturnFalse_WhenHeaderIdDoesNotExist()
//    {
//        // Arrange
//        int headerId = 99999;

//        var command = new DeleteDetailConfigurationByHeaderCommand(headerId);

//        // Act
//        var result = await _mediator.Send(command);

//        // Assert
//        Assert.False(result);
//    }

//}
