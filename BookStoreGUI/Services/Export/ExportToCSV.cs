using System.Data;
using System.IO;
using System.Text;

namespace BookStoreGUI.Services.Export
{
    public class ExportToCSV
    {
        public static void ExportCsv(DataView? tableData, string fileNamePrefix = "Экспорт")
        {
            if (tableData == null || tableData.Table == null || tableData.Table.Rows.Count == 0)
                throw new InvalidOperationException("Нет данных для экспорта.");

            string fullPath = BuildPath(fileNamePrefix);

            using var writer = new StreamWriter(fullPath, false, new UTF8Encoding(true));

            writer.WriteLine(string.Join(";", tableData.Table.Columns.Cast<DataColumn>().Select(c => c.ColumnName)));

            foreach (DataRow row in tableData.Table.Rows)
                writer.WriteLine(string.Join(";", row.ItemArray.Select(v => v?.ToString())));
        }

        private static string BuildPath(string fileNamePrefix)
        {
            string downloadPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");

            string fileName = $"{fileNamePrefix}_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.csv";
            return Path.Combine(downloadPath, fileName);
        }
    }
}
