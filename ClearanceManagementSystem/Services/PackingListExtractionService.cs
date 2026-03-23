using ClearanceManagementSystem.Models;
using ExcelDataReader;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using UglyToad.PdfPig;

namespace ClearanceManagementSystem.Services
{
    public class PackingListExtractionService
    {
        public List<PackingListExtractedRow> ReadExcel(Stream stream)
        {
            var items = new List<PackingListExtractedRow>();

            using (var reader = ExcelReaderFactory.CreateReader(stream))
            {
                var dataSet = reader.AsDataSet();

                if (dataSet == null || dataSet.Tables.Count == 0)
                    return items;

                var table = dataSet.Tables[0];

                foreach (DataRow row in table.Rows)
                {
                    if (row == null) continue;

                    var description = SafeText(row, 0);
                    var quantityText = SafeText(row, 1);
                    var unit = SafeText(row, 2);

                    if (string.IsNullOrWhiteSpace(description))
                        continue;

                    if (!decimal.TryParse(quantityText, out decimal qty))
                        qty = 0;

                    if (qty <= 0)
                        continue;

                    items.Add(new PackingListExtractedRow
                    {
                        Description = description,
                        Quantity = qty,
                        Unit = unit
                    });
                }
            }

            return items;
        }

        public List<PackingListExtractedRow> ReadPdf(string filePath)
        {
            var items = new List<PackingListExtractedRow>();

            using (var document = PdfDocument.Open(filePath))
            {
                foreach (var page in document.GetPages())
                {
                    var text = page.Text;

                    var lines = text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (var line in lines)
                    {
                        var parsed = ParsePdfLine(line);

                        if (parsed.Quantity > 0)
                        {
                            items.Add(new PackingListExtractedRow
                            {
                                Description = parsed.Description,
                                Quantity = parsed.Quantity,
                                Unit = parsed.Unit
                            });
                        }
                    }
                }
            }

            return items;
        }
        private (string Description, decimal Quantity, string Unit) ParsePdfLine(string line)
        {
            var units = new[]
            {
                "Per Head", "Per Set", "Per Doz",
                "KG", "Kg", "kg",
                "PCS", "Pcs", "pcs",
                "Each",
                "Lts", "LTS", "Ltr", "LTR"
            };

            foreach (var unit in units.OrderByDescending(x => x.Length))
            {
                var unitIndex = line.IndexOf(unit, StringComparison.OrdinalIgnoreCase);
                if (unitIndex < 0)
                    continue;

                var beforeUnit = line.Substring(0, unitIndex).Trim();
                var afterUnit = line.Substring(unitIndex + unit.Length).Trim();

                var beforeParts = beforeUnit.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (beforeParts.Length > 1 && decimal.TryParse(beforeParts.Last(), out decimal qtyBefore))
                {
                    var descriptionBefore = string.Join(" ", beforeParts.Take(beforeParts.Length - 1)).Trim();
                    if (!string.IsNullOrWhiteSpace(descriptionBefore))
                        return (descriptionBefore, qtyBefore, unit);
                }

                var afterParts = afterUnit.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (afterParts.Length > 0 && decimal.TryParse(afterParts.First(), out decimal qtyAfter))
                {
                    var descriptionAfter = beforeUnit;
                    if (!string.IsNullOrWhiteSpace(descriptionAfter))
                        return (descriptionAfter, qtyAfter, unit);
                }
            }

            return ("", 0, "");
        }

        private string SafeText(DataRow row, int index)
        {
            if (row.Table.Columns.Count <= index) return "";
            if (row[index] == null || row[index] == DBNull.Value) return "";
            return row[index].ToString().Trim();
        }
    }
}