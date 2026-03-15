using ClearanceManagementSystem.Models;
using ExcelDataReader;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;

namespace ClearanceManagementSystem.Services
{
    public class CustomValuationImportService
    {
        public List<CustomValuationReference> ReadFromCustomBookExcel(Stream stream)
        {
            var result = new List<CustomValuationReference>();

            using (var reader = ExcelReaderFactory.CreateReader(stream))
            {
                var dataSet = reader.AsDataSet();

                if (dataSet == null || dataSet.Tables.Count == 0)
                    return result;

                for (int sheetIndex = 0; sheetIndex < dataSet.Tables.Count; sheetIndex++)
                {
                    var table = dataSet.Tables[sheetIndex];
                    if (table == null || table.Rows.Count == 0)
                        continue;

                    foreach (DataRow row in table.Rows)
                    {
                        if (row == null)
                            continue;

                        var hsCode = SafeText(row, 0);
                        var itemName = SafeText(row, 1);
                        var customsCode = SafeText(row, 2);
                        var unit = SafeText(row, 3);
                        var unitValueRaw = SafeObject(row, 4);
                        var importDutyRaw = SafeObject(row, 5);

                        if (string.IsNullOrWhiteSpace(hsCode) && string.IsNullOrWhiteSpace(itemName))
                            continue;

                        if (ContainsChapter(hsCode) || ContainsChapter(itemName))
                            continue;

                        if (string.IsNullOrWhiteSpace(hsCode))
                            continue;

                        if (string.IsNullOrWhiteSpace(itemName))
                            continue;

                        if (LooksLikeHeading(itemName))
                            continue;

                        var unitValue = ParseMoney(unitValueRaw);
                        var importDutyRate = ParsePercent(importDutyRaw);

                        var record = new CustomValuationReference
                        {
                            ItemName = itemName,
                            Keywords = BuildKeywords(itemName),
                            HsCode = hsCode,
                            Category = customsCode,
                            UnitCustomValue = unitValue,
                            UnitOfMeasure = unit,
                            ImportDutyRate = importDutyRate,
                            IsActive = true
                        };

                        result.Add(record);
                    }
                }
            }

            return result;
        }

        private string SafeText(DataRow row, int index)
        {
            if (row.Table.Columns.Count <= index)
                return "";

            if (row[index] == null || row[index] == DBNull.Value)
                return "";

            return row[index].ToString().Trim();
        }

        private object SafeObject(DataRow row, int index)
        {
            if (row.Table.Columns.Count <= index)
                return null;

            if (row[index] == null || row[index] == DBNull.Value)
                return null;

            return row[index];
        }

        private bool ContainsChapter(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            return text.Trim().ToLower().Contains("chapter");
        }

        private bool LooksLikeHeading(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return true;

            var headingText = text.Trim().ToLower();

            return headingText == "live animals"
                   || headingText == "meat and edible offal"
                   || headingText.Length > 180;
        }

        private decimal ParseMoney(object raw)
        {
            if (raw == null)
                return 0m;

            if (raw is double doubleValue)
                return Convert.ToDecimal(doubleValue);

            if (raw is decimal decimalValue)
                return decimalValue;

            var text = raw.ToString();
            if (string.IsNullOrWhiteSpace(text))
                return 0m;

            text = text.Replace("$", "").Replace(",", "").Trim();

            decimal parsedValue;
            if (decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out parsedValue))
                return parsedValue;

            if (decimal.TryParse(text, out parsedValue))
                return parsedValue;

            return 0m;
        }

        private decimal ParsePercent(object raw)
        {
            if (raw == null)
                return 0m;

            if (raw is double doubleValue)
            {
                var parsedValue = Convert.ToDecimal(doubleValue);
                return parsedValue > 1 ? parsedValue / 100m : parsedValue;
            }

            if (raw is decimal decimalValue)
                return decimalValue > 1 ? decimalValue / 100m : decimalValue;

            var text = raw.ToString();
            if (string.IsNullOrWhiteSpace(text))
                return 0m;

            text = text.Replace("%", "").Replace(",", "").Trim();

            decimal parsedTextValue;
            if (decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out parsedTextValue))
                return parsedTextValue > 1 ? parsedTextValue / 100m : parsedTextValue;

            if (decimal.TryParse(text, out parsedTextValue))
                return parsedTextValue > 1 ? parsedTextValue / 100m : parsedTextValue;

            return 0m;
        }

        private string BuildKeywords(string itemName)
        {
            if (string.IsNullOrWhiteSpace(itemName))
                return "";

            return itemName.ToLower().Trim();
        }
    }
}