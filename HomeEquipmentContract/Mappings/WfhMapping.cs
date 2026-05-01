using FluentAssertions;
using HomeEquipmentContract.Mappings;
using HomeEquipmentContract.Models;
using Xunit;

public class WfhMappingTests
{
    [Fact]
    public void ToAgreementPdf_Sets_DescriptionBasedOnMonitorCount()
    {
        var row = new WfhInventoryRow
        {
            Name = "Nancy Smith",
            Manager = "John Morgan",
            MonitorCount = "2",
            HasDockingStation = "Yes",
            SerialNumberServiceTag = "P20SEP-0839\nP20SEP-0873",
            Computer = "WTR-ENG-21"
        };

        var pdf = WfhMapping.ToAgreementPdf(row, "Test Position");

        pdf.EmployeeName.Should().Be("Nancy Smith");
        pdf.ManagerName.Should().Be("John Morgan");
        pdf.Position.Should().Be("Test Position");
        pdf.IncludeDockRow.Should().BeTrue();
        pdf.Description.Should().Be("Monitors"); // assuming your GetMonitorDescription returns this for 2
    }
}