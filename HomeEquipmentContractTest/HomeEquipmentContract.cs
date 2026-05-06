using FluentAssertions;
using HomeEquipmentContract.Mappings;
using HomeEquipmentContract.Models;

namespace HomeEquipmentContract.Tests
{
    public class WfhMappingTests
    {
        [Fact]
        public void ToAgreementPdf_Sets_Description_BasedOnMonitorCount()
        {
            // Arrange (in-memory data only)
            var row = new WfhInventoryRow
            {
                Name = "Nancy Smith",
                Manager = "John Morgan",
                MonitorCount = "2",
                HasDockingStation = "Yes",
                SerialNumberServiceTag = "P20SEP-0839\nP20SEP-0873",
                Computer = "WTR-ENG-21"
            };

            // Act
            var pdf = WfhMapping.ToAgreementPdf(row, "Test Position");

            // Assert
            pdf.EmployeeName.Should().Be("Nancy Smith");
            pdf.ManagerName.Should().Be("John Morgan");
            pdf.Position.Should().Be("Test Position");

            pdf.IncludeDockRow.Should().BeTrue();
            pdf.Description.Should().Be("Monitors"); // for MonitorCount=2
            //pdf.SerialNumber.Should().Be("P20SEP-0839\nP20SEP-0873");
            pdf.Computer.Should().Be("WTR-ENG-21");
        }
    }
}