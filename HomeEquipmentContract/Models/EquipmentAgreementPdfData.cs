namespace HomeEquipmentContract.Models
{
    public class EquipmentAgreementPdfData
    {
        public string EmployeeName { get; set; } = "";
        public string EmployeeDate { get; set; } = "";
        public string Position { get; set; } = "";      // not in Excel; provide separately or default
        public string ManagerName { get; set; } = "";   // not in Excel; provide separately or default
        public string ManagerDate { get; set; } = "";

        public string AssetTag { get; set; } = "";
        public string SerialNumber { get; set; } = "";  // likely unavailable in your Excel
        public string Qty { get; set; } = "";
        public string Description { get; set; } = "";
        public string Details { get; set; } = "";
        public bool IncludeDockRow { get; set; } = false;

        public string Computer { get; set; } = "";

        public string ComputerCOA { get; set; } = "";

    }
}