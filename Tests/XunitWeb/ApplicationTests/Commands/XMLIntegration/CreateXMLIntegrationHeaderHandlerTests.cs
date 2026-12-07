//using Application.Modules.XMLIntegration.Commands;
//using DTOs.XmlIntegration;
//using Entities.Enums;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.XMLIntegration.Commands.XMLIntegrationCommands;

//namespace XunitWeb.ApplicationTests.Commands.XMLIntegration
//{
//    public class CreateXMLIntegrationHeaderTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public CreateXMLIntegrationHeaderTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task XMLIntegrationHeader_CanBeCreated_With_SftpFolder()
//        {
//            // Arrange
//            var model = new XmlIntegrationHeaderDTO
//            {
//                Name = "Test XML Header2 - SFTP",
//                Description = "XML Header Description",
//                SftpFolder = "/C:/header1",
//                NetworkFolder = null, // IMPORTANT
//                FileName = "ServerResponse.xml",
//                TaskEnabled = true,
//                FtpHostName = "172.16.16.126",
//                FtpUserName = "Admin",
//                FtpPasswordOrKeyFile = "1234",
//                StartDate = DateTime.UtcNow,
//                EndDate = DateTime.UtcNow.AddDays(10),
//                RecurrenceRule = "Daily",
//                LocationType = ExportFolderLocation.SFTPFolder,
//                HeaderEntity = 4
//            };

//            var command = new XMLIntegrationCommands.AddXmlIntegrationCommand(model);

//            // Act
//            var result = await _mediator.Send(command);

//            // Assert
//            Assert.True(result > 0);
//        }
//        [Fact]
//        public async Task XMLIntegrationHeader_CanBeCreated_With_NetworkFolder()
//        {
//            // Arrange
//            var model = new XmlIntegrationHeaderDTO
//            {
//                Name = "Test XML Header - Network",
//                Description = "XML Header Description",
//                SftpFolder = null, // IMPORTANT
//                NetworkFolder = "C:/File",
//                FileName = "basic.xml",
//                TaskEnabled = true,
//                FtpHostName = null,
//                FtpUserName = null,
//                FtpPasswordOrKeyFile = null,
//                StartDate = DateTime.UtcNow,
//                EndDate = DateTime.UtcNow.AddDays(10),
//                RecurrenceRule = "Daily",
//                LocationType = ExportFolderLocation.NetworkFolder,
//                HeaderEntity = 1
//            };

//            var command = new XMLIntegrationCommands.AddXmlIntegrationCommand(model);

//            // Act
//            var result = await _mediator.Send(command);

//            // Assert
//            Assert.True(result > 0);
//        }

//        [Fact]
//        public async Task CreateXMLIntegrationHeader_ShouldThrowException_WhenDuplicateNameExists()
//        {
//            // Arrange
//            var model = new XmlIntegrationHeaderDTO
//            {
//                Name = "Test XML Header - Network",
//                Description = "Duplicate Test",
//                FileName = "test.xml",
//                TaskEnabled = true,
//                LocationType = ExportFolderLocation.NetworkFolder,
//                NetworkFolder = "C:/File",
//                HeaderEntity = 1
//            };

//            // Same name already exists in DB (Seeded data / Test data)
//            var command = new AddXmlIntegrationCommand(model);

//            // Act & Assert
//            var ex = await Assert.ThrowsAsync<ApplicationException>(() =>
//                _mediator.Send(command)
//            );

//            Assert.Contains("already exists", ex.Message);
//        }

//        [Fact]
//        public async Task CreateXMLIntegrationHeader_ShouldFail_WhenNetworkFolderDoesNotExist()
//        {
//            // Arrange
//            var model = new XmlIntegrationHeaderDTO
//            {
//                Name = "Invalid_Network_Path",
//                Description = "Network folder does not exist",
//                NetworkFolder = "Z:/InvalidFolder",
//                FileName = "basic.xml",
//                TaskEnabled = true,
//                LocationType = ExportFolderLocation.NetworkFolder,
//                HeaderEntity = 1
//            };

//            var command = new XMLIntegrationCommands.AddXmlIntegrationCommand(model);

//            // Act & Assert
//            var ex = await Assert.ThrowsAsync<ApplicationException>(() =>
//                _mediator.Send(command)
//            );

//            Assert.Equal("Network folder does not exist", ex.Message);
//        }

//    }
//}
