using System.ComponentModel.DataAnnotations;
using System.Text;
using Interfaces;
using MediatR;
using Telerik.Windows.Documents.Spreadsheet.FormatProviders.OpenXml.Xlsx;
using Telerik.Windows.Documents.Spreadsheet.Model;
using static Application.Modules.ResourceString.Commands.ResourceStringCommands;
using CellRange = Telerik.Windows.Documents.Spreadsheet.Model.CellRange;

namespace Application.Modules.ResourceString.Handler
{
    public class ImportResourceStringHandler(IResourceString repository) : IRequestHandler<ImportResourceStringCommand, bool>
    {
        private readonly IResourceString _repository = repository;

        public async Task<bool> Handle(ImportResourceStringCommand request, CancellationToken cancellationToken)
        {
            //var file = request.File;

            if (request.File == null || request.File.Length == 0)
            {
                throw new ValidationException("No file uploaded.");
            }

            var fileExt = Path.GetExtension(request.File.FileName).ToLower();
            var rows = new List<(string TypeName, string ResourceString, string Translation, string LanguageName)>();

            try
            {
                switch (fileExt)
                {
                    case ".csv":
                        using (var reader = new StreamReader(request.File.OpenReadStream(), Encoding.UTF8))
                        {
                            var lines = new List<string>();
                            while (!reader.EndOfStream)
                            {
                                var line = await reader.ReadLineAsync();
                                if (line != null)
                                    lines.Add(line);
                            }

                            for (int i = 1; i < lines.Count; i++)
                            {
                                var cols = lines[i].Split(',');
                                if (cols.Length < 4) continue;

                                rows.Add((
                                    TypeName: cols[0].Trim(),
                                    ResourceString: cols[1].Trim(),
                                    Translation: cols[2].Trim(),
                                    LanguageName: cols[3].Trim()
                                ));
                            }
                        }
                        break;

                    case ".xlsx":
                        using (var stream = request.File.OpenReadStream())
                        {
                            var provider = new XlsxFormatProvider();
                            Workbook workbook = provider.Import(stream, null);
                            Worksheet sheet = workbook.Worksheets[0];
                            CellRange range = sheet.UsedCellRange;

                            for (int r = range.FromIndex.RowIndex + 1; r <= range.ToIndex.RowIndex; r++)
                            {
                                string? type = sheet.Cells[r, 0].GetValue().Value.RawValue?.Trim();
                                string? res = sheet.Cells[r, 1].GetValue().Value.RawValue?.Trim();
                                string? trn = sheet.Cells[r, 2].GetValue().Value.RawValue?.Trim();
                                string? lang = sheet.Cells[r, 3].GetValue().Value.RawValue?.Trim();

                                if (!string.IsNullOrEmpty(type) && !string.IsNullOrEmpty(res))
                                {
                                    rows.Add((
                                        TypeName: type,
                                        ResourceString: res,
                                        Translation: trn ?? "",
                                        LanguageName: lang ?? ""
                                    ));
                                }
                            }
                        }
                        break;

                    default:
                        return false;
                }

                var languageList = await _repository.GetLanguage();
                var defaultLang = languageList.FirstOrDefault(x => string.Equals(x.Name, "English", StringComparison.OrdinalIgnoreCase));
                int defaultLangId = defaultLang?.ID ?? 1;

                foreach (var row in rows)
                {
                    var typeId = await _repository.GetTypeIdByName(row.TypeName);
                    if (!typeId.HasValue) 
                        continue;

                    var lang = languageList.FirstOrDefault(x =>
                        string.Equals(x.Name, row.LanguageName, StringComparison.OrdinalIgnoreCase));

                    int languageId = lang?.ID ?? defaultLangId;

                    var existing = await _repository.GetByTypeAndResource(row.TypeName, row.ResourceString, languageId);

                    if (existing == null)
                    {
                        await _repository.Create(new Entities.Models.ResourceString.ResourceStringModel
                        {
                            ResourceTypeId = typeId.Value,
                            Resourcestring = row.ResourceString,
                            Translation = row.Translation,
                            LanguageId = languageId
                        });
                    }
                    else
                    {
                        existing.Translation = row.Translation;
                        existing.LanguageId = languageId;
                        await _repository.Update(existing);
                    }

                }
                return true;
            }
            catch 
            {
                return false;
               
            }
        }

    }

}

