//using Application.Modules.XMLIntegration.Commands;
//using DTOs.XmlIntegration;
//using Entities.Enums;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Commands.XMLIntegration
//{
//    public class UpdateXMLIntegrationHeaderTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public UpdateXMLIntegrationHeaderTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task XMLIntegrationHeader_CanBeUpdated_With_SftpFolder()
//        {
//            // ---------- Arrange ----------
//            var updateModel = new XmlIntegrationHeaderDTO
//            {
//                Id = 6,
//                Name = "Updated XML Header - SFTP",
//                Description = "Updated Header Description",
//                SftpFolder = "/C:/header1",
//                NetworkFolder = null, // IMPORTANT
//                FileName = "ServerResponse.xml",
//                TaskEnabled = false,
//                FtpHostName = "172.16.16.126",
//                FtpUserName = "Admin",
//                FtpPasswordOrKeyFile = "1234",
//                StartDate = DateTime.UtcNow.AddDays(1),
//                EndDate = DateTime.UtcNow.AddDays(15),
//                RecurrenceRule = "Weekly",
//                LocationType = ExportFolderLocation.SFTPFolder,
//                HeaderEntity = 2
//            };

//            var command = new XMLIntegrationCommands.UpdateXmlIntegrationCommand(updateModel);

//            // ---------- Act ----------
//            var result = await _mediator.Send(command);

//            // ---------- Assert ----------
//            Assert.Equal(6, result);
//        }

//        [Fact]
//        public async Task XMLIntegrationHeader_CanBeUpdated_With_NetworkFolder()
//        {
//            // ---------- Arrange ----------
//            var updateModel = new XmlIntegrationHeaderDTO
//            {
//                Id = 1,
//                Name = "Updated XML Header - Network",
//                Description = "Updated Header Description",
//                SftpFolder = null, // IMPORTANT
//                NetworkFolder = "C:/File",
//                FileName = "basic.xml",
//                TaskEnabled = false,
//                FtpHostName = null,
//                FtpUserName = null,
//                FtpPasswordOrKeyFile = null,
//                StartDate = DateTime.UtcNow.AddDays(1),
//                EndDate = DateTime.UtcNow.AddDays(15),
//                RecurrenceRule = "Weekly",
//                LocationType = ExportFolderLocation.NetworkFolder,
//                HeaderEntity = 2
//            };

//            var command = new XMLIntegrationCommands.UpdateXmlIntegrationCommand(updateModel);

//            // Act
//            var result = await _mediator.Send(command);

//            //  Assert 
//            Assert.Equal(1, result);
//        }

//        [Fact]
//        public async Task XMLIntegrationHeader_ShouldThrowException_WhenDuplicateNameExists()
//        {
//            // Arrange
//            var model = new XmlIntegrationHeaderDTO
//            {
//                Id = 1,
//                Name = "Updated XML Header - Network",
//                Description = "Duplicate Test",
//                FileName = "test.xml",
//                TaskEnabled = true,
//                LocationType = ExportFolderLocation.NetworkFolder,
//                NetworkFolder = "C:/File",
//                HeaderEntity = 1
//            };

//            // Same name already exists in DB (Seeded data / Test data)
//            var command = new XMLIntegrationCommands.UpdateXmlIntegrationCommand(model);

//            // Act & Assert
//            var ex = await Assert.ThrowsAsync<ApplicationException>(() =>
//                _mediator.Send(command)
//            );

//            Assert.Contains("already exists", ex.Message);
//        }

//        [Fact]
//        public async Task UpdateXmlIntegration_ShouldThrowException_WhenIdIsInvalid()
//        {
//            // Arrange
//            var model = new XmlIntegrationHeaderDTO
//            {
//                Id = 0,
//                Name = "Invalid Update"
//            };

//            var command = new XMLIntegrationCommands.UpdateXmlIntegrationCommand(model);

//            // Act & Assert
//            var ex = await Assert.ThrowsAsync<ApplicationException>(() =>
//                _mediator.Send(command)
//            );

//            Assert.Equal("Invalid ID for update operation.", ex.Message);
//        }

//        [Fact]
//        public async Task UpdateXmlIntegration_ShouldThrowException_WhenRecordNotFound()
//        {
//            // Arrange
//            var model = new XmlIntegrationHeaderDTO
//            {
//                Id = 99999, // not exists
//                Name = "Not Found Test"
//            };

//            var command = new XMLIntegrationCommands.UpdateXmlIntegrationCommand(model);

//            // Act & Assert
//            var ex = await Assert.ThrowsAsync<ApplicationException>(() =>
//                _mediator.Send(command)
//            );

//            Assert.Equal("XML Integration not found.", ex.Message);
//        }

//        [Fact]
//        public async Task UpdateXmlIntegration_ShouldThrowException_WhenNetworkFolderInvalid()
//        {
//            // Arrange
//            var model = new XmlIntegrationHeaderDTO
//            {
//                Id = 3,
//                Name = "Update Network Invalid",
//                LocationType = ExportFolderLocation.NetworkFolder,
//                NetworkFolder = "Z:/InvalidPath",
//                FileName = "test.xml",
//                HeaderEntity = 1
//            };

//            var command = new XMLIntegrationCommands.UpdateXmlIntegrationCommand(model);

//            // Act & Assert
//            var ex = await Assert.ThrowsAsync<ApplicationException>(() =>
//                _mediator.Send(command)
//            );

//            Assert.Equal("Network folder does not exist", ex.Message);
//        }

//    }
//}
