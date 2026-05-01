using HomeEquipmentContract.Mappings;
using HomeEquipmentContract.Models;

namespace HomeEquipmentContractTest
{
    public class WfhMappingTests
    {
        [Fact]
        public void ToAgreementPdf_Sets_ManagerName_From_Excel_Row()
        {
            var row = new WfhInventoryRow
            {
                Name = "Nancy Smith",
                Manager = "John Morgan",
                MonitorCount = "2"
            };

            var result = WfhMapping.ToAgreementPdf(row, "Engineer");

            Assert.Equal("Nancy Smith", result.EmployeeName);
            Assert.Equal("John Morgan", result.ManagerName);
            Assert.Equal("Engineer", result.Position);
        }
    }
}
