using ClosedXML.Excel;
using HomeEquipmentContract.Models;
using System.Globalization;

namespace HomeEquipmentContract.Services.Excel
{
    public interface IWfhInventoryExcelReaderService
    {
        WfhInventoryRow? GetByEmail(string excelPath, string email);
    }

    public class WfhInventoryExcelReaderService : IWfhInventoryExcelReaderService
    {
        public WfhInventoryRow? GetByEmail(string excelPath, string email)
        {
            using var wb = new XLWorkbook(excelPath);
            var ws = wb.Worksheet(1);

            // Build header map from row 1
            var headerMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var cell in ws.Row(1).CellsUsed())
            {
                var header = cell.GetString().Trim();
                if (!string.IsNullOrWhiteSpace(header))
                    headerMap[header] = cell.Address.ColumnNumber;
            }

            int lastRow = ws.LastRowUsed()?.RowNumber() ?? 1;

            for (int r = 2; r <= lastRow; r++)
            {
                var row = ws.Row(r);
                if (row.IsEmpty()) continue;

                string rowEmail = GetCell(row, headerMap, "Email");
                if (!string.Equals(rowEmail?.Trim(), email?.Trim(), StringComparison.OrdinalIgnoreCase))
                    continue;

                return new WfhInventoryRow
                {
                    Email = GetCell(row, headerMap, "Email"),
                    Name = GetCell(row, headerMap, "Name"),
                    Position = GetCell(row, headerMap, "Position"),
                    Manager = GetCell(row, headerMap, "Manager"),
                    Computer = GetCell(row, headerMap, "Computer"),
                    HasCityMonitor = GetCell(row, headerMap, "Do you have a City provided monitor?"),
                    MonitorCount = GetCell(row, headerMap, "How many monitors do you have?"),
                    SerialNumberServiceTag = GetCell(row, headerMap, "Serial Number/Service Tag"),

                    HasDockingStation = GetCell(row, headerMap, "Do you have a city provided docking station?"),
                    DockMonitorCables = GetCell(row, headerMap, "Please identify the type of cables you have for connecting your dock and monitor"),
                    HasMouseKeyboard = GetCell(row, headerMap, "Do you have a city provide mouse and Keyboard?"),
                    HasWebCam = GetCell(row, headerMap, "Do you have a city provided web cam?"),
                    OtherEquipment = GetCell(row, headerMap, "Please list any other city provided equipment that you have for your work from home environment."),
                    ComputerCOA = GetCell(row, headerMap, "Computer_COA"),
                };
            }

            return null;
        }

        private static string GetCell(IXLRow row, Dictionary<string, int> headerMap, string header)
        {
            if (!headerMap.TryGetValue(header, out int col))
                return string.Empty;

            var cell = row.Cell(col);

            if (cell.DataType == XLDataType.DateTime)
                return cell.GetDateTime().ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);

            return cell.GetString().Trim();
        }
    }
}