namespace HomeEquipmentContract.Models
{
    public class WfhInventoryRow
    {
        public string Email { get; set; } = "";
        public string Name { get; set; } = "";
        public string Manager { get; set; } = "";

        public string Position { get; set; } = "";
        public string HasCityMonitor { get; set; } = "";
        public string MonitorCount { get; set; } = "";
        public string SerialNumberServiceTag { get; set; } = "";

        public string HasDockingStation { get; set; } = "";
        public string DockMonitorCables { get; set; } = "";
        public string HasMouseKeyboard { get; set; } = "";
        public string HasWebCam { get; set; } = "";
        public string OtherEquipment { get; set; } = "";

        public string Computer { get; set; } = "";

        public string ComputerCOA { get; set; } = "";
    }
}