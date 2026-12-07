using Entities.Enums;
using Entities.Models.FileIntegration;
using Interfaces;
using Renci.SshNet;
using Renci.SshNet.Common;
using Serilog;
using System.Net.Sockets;
using System.Reflection;
using static DapperDB.DapperDbContext;

namespace Services
{
    public interface IFileIntegrationValidationService
    {
        Task<string> ValidateHeaderConfiguration(FileIntegrationHeaderModel request);
    }

    public class FileIntegrationValidationService(DapperDB.DapperDbContext.DbContext context, IFileIntegration headerRepository) : IFileIntegrationValidationService
    {
        private readonly DbContext _context = context;
        private readonly IFileIntegration _headerRepository = headerRepository;

        public async Task<string> ValidateHeaderConfiguration(FileIntegrationHeaderModel request)
        {
            try
            {
                var connection = _context.CreateConnection();

                // ====== Validate File Extension ======
                if (!string.IsNullOrEmpty(request.FileName))
                {
                    var ext = Path.GetExtension(request.FileName).ToLowerInvariant();
                    if (ext != ".csv" && ext != ".xlsx")
                        return "Only .csv or .xlsx files are supported.";
                }

                // ====== Validate Network Folder ======
                if (request.ExportFolderLocationType == ExportFolderLocation.NetworkFolder &&
                    !string.IsNullOrWhiteSpace(request.NetworkFolder))
                {
                    bool exists = await Task.Run(() => Directory.Exists(request.NetworkFolder));
                    if (!exists)
                        return "Network folder does not exist.";
                }

                // ====== Validate SFTP Configuration ======
                if (request.ExportFolderLocationType == ExportFolderLocation.SFTPFolder &&
                    (!string.IsNullOrEmpty(request.SFTPHostName) ||
                     !string.IsNullOrEmpty(request.SFTPUserName) ||
                     !string.IsNullOrEmpty(request.SFTPPassword) ||
                     !string.IsNullOrEmpty(request.SFTPFolder)))
                {
                    //if(string.IsNullOrEmpty(request.SFTPHostName) ||
                    // string.IsNullOrEmpty(request.SFTPUserName) ||
                    // string.IsNullOrEmpty(request.SFTPPassword) ||
                    // string.IsNullOrEmpty(request.SFTPFolder))
                    //{
                    //    throw new ApplicationException("Required fields");
                    //}

                    //request = await _headerRepository.ApplySFTPCredentials(request);

                    var hostName = request.SFTPHostName?.Trim();
                    bool isValidHost = Uri.CheckHostName(hostName) != UriHostNameType.Unknown;
                    if (!isValidHost)
                        return "Invalid SFTP Host Name.";

                    bool isHostReachable = await CheckHostReachability( hostName!);
                    if (!isHostReachable)
                        return "SFTP host is not reachable.";

                    var sftpResult = ValidateSftpFolderAndFile(request);
                    if (!string.IsNullOrEmpty(sftpResult))
                        return sftpResult;
                }

                return string.Empty; // All validations passed
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Exception in {Method}", MethodBase.GetCurrentMethod()?.Name ?? "UnknownMethod");
                return $"Validation error: {ex.Message}";
            }
        }

        private async Task<bool> CheckHostReachability(string hostName)
        {
            return await Task.Run(() =>
            {
                try
                {
                    using var tcpClient = new TcpClient();
                    var connectTask = tcpClient.ConnectAsync(hostName, 22);
                    return connectTask.Wait(TimeSpan.FromSeconds(5)) && tcpClient.Connected;
                }
                catch { return false; }
            });
        }

        private static string ValidateSftpFolderAndFile(FileIntegrationHeaderModel request)
        {
            try
            {
                var connectionInfo = new Renci.SshNet.ConnectionInfo(
                    request.SFTPHostName?.Trim(),
                    request.SFTPUserName?.Trim(),
                    new PasswordAuthenticationMethod(request.SFTPUserName?.Trim(), request.SFTPPassword?.Trim())
                );

                using var sftpClient = new SftpClient(connectionInfo);
                sftpClient.Connect();

                if (!sftpClient.IsConnected)
                    return "Failed to connect to SFTP server.";

                var folderPath = request.SFTPFolder?.TrimEnd('/') ?? "/";
                folderPath = folderPath.StartsWith("/") ? folderPath : "/" + folderPath;

                if (!sftpClient.Exists(folderPath))
                    return "The entered SFTP folder does not exist.";

                if (!string.IsNullOrWhiteSpace(request.FileName) && request.DirectionType == (int)IntegrationDirection.Inbound)
                {
                    var remoteFilePath = $"{folderPath}/{request.FileName}";
                    if (!sftpClient.Exists(remoteFilePath))
                        return "SFTP file does not exist at the specified location.";
                }

                sftpClient.Disconnect();
                return string.Empty;
            }
            catch (SshAuthenticationException)
            {
                return "Invalid SFTP username or password.";
            }
            catch (SshConnectionException)
            {
                return "Could not establish connection to SFTP host.";
            }
            catch (TimeoutException)
            {
                return "SFTP connection timed out.";
            }
            catch (Exception ex)
            {
                Log.Error(ex, "SFTP Validation Error in {Method}", MethodBase.GetCurrentMethod()?.Name ?? "UnknownMethod");
                return $"Unexpected SFTP error: {ex.Message}";
            }
        }
    }
}