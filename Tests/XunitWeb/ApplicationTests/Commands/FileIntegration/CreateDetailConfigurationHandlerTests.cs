//using Application.Modules.FileIntegration.Commands;
//using DTOs.FileIntegrations;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Commands.FileIntegration;

//public class CreateDetailConfigurationCommandTests : BaseTest
//{
//    private readonly IMediator _mediator;

//    public CreateDetailConfigurationCommandTests()
//    {
//        _mediator = Services.GetRequiredService<IMediator>();
//    }

//    [Fact]
//    public async Task Handle_ShouldInsertDetail_AndReturnId()
//    {
       
//        var detail = new CreateDetailDTO
//        {
//            HeaderConfigurationID = 17,
//            FileFieldName = "CustomerName"
//        };

//        var result = await _mediator.Send(
//            new CreateDetailConfigurationCommand(detail));

//        Assert.True(result > 0);
//    }

//    [Fact]
//    public async Task CreateDetail_ShouldFail_WhenHeaderDoesNotExist()
//    {
//        var detail = new CreateDetailDTO
//        {
//            HeaderConfigurationID = -1,
//            FileFieldName = "Invalid"
//        };

//        await Assert.ThrowsAsync<Microsoft.Data.SqlClient.SqlException>(() =>
//            _mediator.Send(new CreateDetailConfigurationCommand(detail)));
//    }
//}

