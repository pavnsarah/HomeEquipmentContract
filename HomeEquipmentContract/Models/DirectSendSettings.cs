namespace HomeEquipmentContract.Models
{
    public class DirectSendSettings
    {
        public string SmtpHost { get; set; } = "";
        public int SmtpPort { get; set; } = 25;
        public string FromEmail { get; set; } = "";
        public string FromName { get; set; } = "";
    }
}
