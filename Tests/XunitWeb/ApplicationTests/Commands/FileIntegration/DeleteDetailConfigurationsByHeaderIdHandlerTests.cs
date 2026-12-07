//using Application.Modules.FileIntegration.Commands;
//using DTOs.FileIntegrations;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Commands.FileIntegration;

//public class DeleteDetailConfigurationsByHeaderIdCommandTests : BaseTest
//{
//    private readonly IMediator _mediator;

//    public DeleteDetailConfigurationsByHeaderIdCommandTests()
//    {
//        _mediator = Services.GetRequiredService<IMediator>();
//    }

//    [Fact]
//    public async Task Handle_ShouldDeleteAllDetails_ByHeaderId()
//    {
       

//        // Act
//        var result = await _mediator.Send(
//            new DeleteDetailConfigurationsByHeaderIdCommand(17));

//        // Assert
//        Assert.IsType<bool>(result);
//        Assert.True(result);
//    }
//    [Fact]
//    public async Task Handle_ShouldReturnFalse_WhenHeaderHasNoDetails()
//    {
   

//        // Act
//        var result = await _mediator.Send(
//            new DeleteDetailConfigurationsByHeaderIdCommand(23));

//        // Assert
//        Assert.IsType<bool>(result);
//        Assert.False(result);
//    }
//    [Fact]
//    public async Task Handle_ShouldReturnFalse_WhenHeaderIdIsInvalid()
//    {
//        // Act
//        var result = await _mediator.Send(
//            new DeleteDetailConfigurationsByHeaderIdCommand(100));

//        // Assert
//        Assert.IsType<bool>(result);
//        Assert.False(result);
//    }
//}
