//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPushIntegration.Commands.RestPushIntegrationCommand;

//public class DeleteIntegrationHandlerTests : BaseTest
//{
//    private readonly IMediator _mediator;

//    public DeleteIntegrationHandlerTests()
//    {
//        _mediator = Services.GetRequiredService<IMediator>();
//    }

//    [Fact]
//    public async Task Integration_CanBeDeleted()
//    {
//        var command = new DeleteIntegrationCommand(1003);

//        var result = await _mediator.Send(command);

//        Assert.IsType<bool>(result);
//    }

//    [Fact]
//    public async Task Integration_ReturnsFalse_WhenHeaderIDNotExist()
//    {
//        // Arrange
//        var command = new DeleteIntegrationCommand(99999); // non-existing but valid ID

//        // Act
//        var result = await _mediator.Send(command);

//        // Assert
//        Assert.False(result);
//    }

//    [Fact]
//    public async Task Integration_ReturnsFalse_WhenIdIsZero()
//    {

//        var command = new DeleteIntegrationCommand(0);

//        // Act
//        var result = await _mediator.Send(command);

//        // Assert
//        Assert.False(result);
//    }

//}
