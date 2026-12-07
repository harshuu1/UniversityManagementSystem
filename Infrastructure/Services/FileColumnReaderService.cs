using Entities.Enums;
using ExcelDataReader;
using Renci.SshNet;
using Serilog;
using System.Reflection;
using System.Xml;
using static Entities.Models.FileIntegration.FileIntegrationHeaderModel;

namespace Services
{
    #region Interface

    public interface IFileColumnReaderService
    {
        Task<(bool IsSuccess, object Result)> GetFileColumnsAsync(FileColumnsRequest request);
    }

    #endregion Interface

    #region Methods

    public class FileColumnReaderService : IFileColumnReaderService
    {
        public async Task<(bool IsSuccess, object Result)> GetFileColumnsAsync(FileColumnsRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.FileName))
                    return (false, "File name is missing.");

                var ext = Path.GetExtension(request.FileName).ToLower();
                List<string> columns = new();
                Stream? fileStream = null;

                // ===== Network Folder =====
                if (!string.IsNullOrEmpty(request.NetworkFolder))
                {
                    string filePath = Path.Combine(request.NetworkFolder, request.FileName);
                    if (!File.Exists(filePath))
                        return (false, $"file does not exist.");

                    fileStream = File.OpenRead(filePath);
                }

                // ===== SFTP Folder =====
                else if (!string.IsNullOrEmpty(request.SFTPFolder))
                {
                    if (string.IsNullOrEmpty(request.SFTPHostName) ||
                        string.IsNullOrEmpty(request.SFTPUserName) ||
                        string.IsNullOrEmpty(request.SFTPPassword))
                        return (false, "Missing SFTP connection details.");

                    try
                    {
                        var connectionInfo = new ConnectionInfo(
                            request.SFTPHostName,
                            request.SFTPUserName,
                            new PasswordAuthenticationMethod(request.SFTPUserName, request.SFTPPassword))
                        {
                            Timeout = TimeSpan.FromSeconds(30),
                            Encoding = System.Text.Encoding.UTF8
                        };

                        using var client = new SftpClient(connectionInfo);
                        client.Connect();

                        if (!client.IsConnected)
                            return (false, "Failed to connect to SFTP server.");

                        string sftpFolder = request.SFTPFolder?.TrimEnd('/') ?? "";
                        string remoteFilePath = string.IsNullOrEmpty(sftpFolder)
                            ? request.FileName
                            : $"{(sftpFolder.StartsWith("/") ? sftpFolder : "/" + sftpFolder)}/{request.FileName}";

                        if (!client.Exists(remoteFilePath))
                            return (false, $"SFTP file not found: {remoteFilePath}");

                        fileStream = new MemoryStream();
                        client.DownloadFile(remoteFilePath, fileStream);
                        fileStream.Position = 0;

                        client.Disconnect();
                    }
                    catch (Exception sftpEx)
                    {
                        Log.Error(sftpEx, "SFTP Error in {Method}", MethodBase.GetCurrentMethod()?.Name ?? "UnknownMethod");
                        return (false, $"SFTP Error: {sftpEx.Message}");
                    }
                }
                else
                {
                    return (false, "Invalid folder or missing SFTP credentials.");
                }

                // ===== Process File =====
                if (fileStream != null)
                {
                    if (ext == ".csv")
                    {
                        using var reader = new StreamReader(fileStream);
                        var headerLine = await reader.ReadLineAsync();
                        if (string.IsNullOrEmpty(headerLine))
                            return (false, "CSV header missing.");

                        var headerColumns = headerLine.Split(',');
                        for (int i = 0; i < headerColumns.Length; i++)
                            columns.Add(string.IsNullOrWhiteSpace(headerColumns[i]) ? $"Column{i + 1}" : headerColumns[i].Trim());
                    }
                    else if (ext == ".xlsx")
                    {
                        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
                        using var reader = ExcelReaderFactory.CreateReader(fileStream);
                        if (reader.Read())
                        {
                            for (int i = 0; i < reader.FieldCount; i++)
                                columns.Add(reader.GetValue(i)?.ToString() ?? $"Column{i + 1}");
                        }
                    }
                    else if (ext == ".xml")
                    {
                        fileStream.Position = 0; // Reset stream

                        var xmlDoc = new XmlDocument();
                        xmlDoc.Load(fileStream);

                        // Get root element
                        var root = xmlDoc.DocumentElement;

                        if (root == null)
                            return (false, "Invalid XML structure.");

                        var columnsSet = new HashSet<string>();

                        ReadXmlNodes(root, string.Empty, columnsSet);

                        // If you need List later
                        columns = [.. columnsSet];

                        //// Assume first record inside root
                        //XmlNode? firstRecord = root.FirstChild;

                        //if (firstRecord == null)
                        //    return (false, "XML does not contain any nodes.");

                        //int idx = 1;
                        //foreach (XmlNode node in firstRecord.ChildNodes)
                        //{
                        //    string colName = string.IsNullOrWhiteSpace(node.Name)
                        //        ? $"Column{idx}"
                        //        : node.Name;
                        //    columns.Add(colName);
                        //    idx++;
                        //}
                    }
                    else
                    {
                        return (false, "Unsupported file type. Only .csv and .xlsx are allowed.");
                    }

                    fileStream.Dispose();
                }

                return (true, columns);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in {Method}", MethodBase.GetCurrentMethod()?.Name ?? "UnknownMethod");
                return (false, $"Error while reading file: {ex.Message}");
            }   
        }

        private void ReadXmlNodes(XmlNode node, string currentPath, HashSet<string> columns)
        {
            if (node.NodeType != XmlNodeType.Element)
                return;

            string newPath = string.IsNullOrEmpty(currentPath) ? node.Name: $"{currentPath}/{node.Name}";

            // Leaf node (actual field)
            if (!node.HasChildNodes || node.ChildNodes.Cast<XmlNode>().All(n => n.NodeType == XmlNodeType.Text))
            {
                columns.Add(newPath); // HashSet auto removes duplicates
                return;
            }
            foreach (XmlNode child in node.ChildNodes) 
            {
                ReadXmlNodes(child, newPath, columns);
            }
        }
    }
}

        #endregion Methods
