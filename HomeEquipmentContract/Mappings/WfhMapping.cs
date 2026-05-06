using System;
using HomeEquipmentContract.Models;

namespace HomeEquipmentContract.Mappings
{
    public static class WfhMapping
    {
        public static EquipmentAgreementPdfData ToAgreementPdf(WfhInventoryRow row, string position)
        {
            if (row is null) throw new ArgumentNullException(nameof(row));

            var pdf = new EquipmentAgreementPdfData
            {
                EmployeeName = row.Name ?? string.Empty,
                ManagerName = row.Manager ?? string.Empty,
                Position = !string.IsNullOrWhiteSpace(row.Position)
                    ? row.Position.Trim()
                    : (position ?? string.Empty).Trim(),
                IncludeDockRow = string.Equals(row.HasDockingStation, "Yes", StringComparison.OrdinalIgnoreCase),
                Computer = row.Computer ?? string.Empty,
                ComputerCOA = row.ComputerCOA ?? ""
            };

            // Description based on MonitorCount
            if (int.TryParse(row.MonitorCount, out var monitorCount))
            {
                if (monitorCount <= 0)
                    pdf.Description = "No Monitors";
                else if (monitorCount == 1)
                    pdf.Description = "Monitor";
                else
                    pdf.Description = "Monitors";
            }
            else
            {
                pdf.Description = string.IsNullOrWhiteSpace(row.HasCityMonitor) ? string.Empty : row.HasCityMonitor;
            }

            // Details and Qty from SerialNumberServiceTag (split on newlines)
            if (!string.IsNullOrWhiteSpace(row.SerialNumberServiceTag))
            {
                var serials = row.SerialNumberServiceTag
                    .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

                pdf.Details = string.Join(", ", serials);
                pdf.Qty = serials.Length.ToString();
            }

            return pdf;
        }
    }
}
