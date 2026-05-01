namespace HomeEquipmentContract.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailWithAttachmentAsync(
            string toEmail,
            string subject,
            string body,
            string attachmentPath);
    }
}
