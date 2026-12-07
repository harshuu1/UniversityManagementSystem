using Entities.Enums;

namespace Application.Extension
{
    public static class FileExtensionHelper
    {
        public static readonly Dictionary<FileType, string> ExtensionMap =
            new()
            {
                { FileType.JPG, ".jpg" },
                { FileType.JPEG, ".jpeg" },
                { FileType.PNG, ".png" },
                { FileType.SVG, ".svg" },
                { FileType.WEBP, ".webp" },
                { FileType.PDF, ".pdf" },
                { FileType.DOC, ".doc" },
                { FileType.DOCX, ".docx" },
                { FileType.TXT, ".txt" },
                { FileType.XLS, ".xls" },
                { FileType.XLSX, ".xlsx" },
                { FileType.CSV, ".csv" },
                { FileType.PPT, ".ppt" },
                { FileType.PPTX, ".pptx" },
                { FileType.ZIP, ".zip" },
                { FileType.RAR, ".rar" },
                { FileType.TRDX, ".trdx" }
            };

        public static bool IsValid(string extension)
        {
            extension = extension.ToLower();
            return ExtensionMap.ContainsValue(extension);
        }
    }
}