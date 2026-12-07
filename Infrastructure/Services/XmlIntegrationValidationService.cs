using Entities.Enums;
using Entities.Models.XmlIntegration;

namespace Services
{
    public interface IXmlIntegrationValidationService
    {
        Task ValidateSftpAsync(XmlIntegration entity);
    }

    public class XmlIntegrationValidationService : IXmlIntegrationValidationService
    {
        public async Task ValidateSftpAsync(XmlIntegration entity)
        {
            if (entity == null)
                throw new ApplicationException(nameof(entity));

            switch (entity.LocationType)
            {
                case ExportFolderLocation.NetworkFolder:
                    ValidateNetworkFolder(entity);
                    break;

                case ExportFolderLocation.SFTPFolder:
                    await ValidateSftpFolderAsync(entity);
                    break;

                default:
                    throw new ApplicationException("Unknown folder location type.");
            }
        }

        private static void ValidateNetworkFolder(XmlIntegration entity)
        {
            if (string.IsNullOrWhiteSpace(entity.NetworkFolder) ||
                string.IsNullOrWhiteSpace(entity.FileName))
                return;

            var folderPath = entity.NetworkFolder.Trim();

            if (!Directory.Exists(folderPath))
                throw new ApplicationException("Network folder does not exist");

            var filePath = Path.Combine(folderPath, entity.FileName);
            if (!File.Exists(filePath))
                throw new ApplicationException("File not found in network folder");
        }

        private static async Task ValidateSftpFolderAsync(XmlIntegration entity)
        {
            if (string.IsNullOrWhiteSpace(entity.FtpHostName) ||
                string.IsNullOrWhiteSpace(entity.FtpUserName) ||
                string.IsNullOrWhiteSpace(entity.FtpPasswordOrKeyFile) ||
                string.IsNullOrWhiteSpace(entity.SftpFolder) ||
                string.IsNullOrWhiteSpace(entity.FileName))
                return;

            var hostName = entity.FtpHostName.Trim();
            bool isValidHost = Uri.CheckHostName(hostName) != UriHostNameType.Unknown;
            if (!isValidHost)
                throw new ApplicationException("Invalid SFTP Host Name.");

            bool isHostReachable = await Task.Run(() =>
            {
                try
                {
                    using var tcpClient = new System.Net.Sockets.TcpClient();
                    var connectTask = tcpClient.ConnectAsync(hostName, 22);
                    return connectTask.Wait(TimeSpan.FromSeconds(5)) && tcpClient.Connected;
                }
                catch
                {
                    return false;
                }
            });

            if (!isHostReachable)
                throw new ApplicationException("SFTP host is not reachable.");

            try
            {
                var connectionInfo = new Renci.SshNet.ConnectionInfo(
                    hostName,
                    entity.FtpUserName.Trim(),
                    new Renci.SshNet.PasswordAuthenticationMethod(entity.FtpUserName.Trim(), entity.FtpPasswordOrKeyFile.Trim())
                );

                using var sftpClient = new Renci.SshNet.SftpClient(connectionInfo);
                sftpClient.Connect();

                if (!sftpClient.IsConnected)
                    throw new ApplicationException("Failed to connect to SFTP server.");

                entity.SftpFolder = entity.SftpFolder.Trim().TrimEnd('/');
                if (!entity.SftpFolder.StartsWith("/"))
                    entity.SftpFolder = "/" + entity.SftpFolder;

                var folderPath = entity.SftpFolder;
                if (!sftpClient.Exists(folderPath))
                    throw new ApplicationException("The entered SFTP folder does not exist.");

                var remoteFilePath = $"{folderPath}/{entity.FileName}";
                if (!sftpClient.Exists(remoteFilePath))
                    throw new ApplicationException("The specified file does not exist on SFTP.");

                sftpClient.Disconnect();
            }
            catch (Renci.SshNet.Common.SshAuthenticationException)
            {
                throw new ApplicationException("Invalid SFTP username or password.");
            }
            catch (Renci.SshNet.Common.SshConnectionException)
            {
                throw new ApplicationException("Could not establish connection to SFTP host.");
            }
            catch (TimeoutException)
            {
                throw new ApplicationException("SFTP connection timed out.");
            }
        }
    }
}
