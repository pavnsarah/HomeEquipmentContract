using HomeEquipmentContract.Models;

namespace HomeEquipmentContract.Services.Interfaces
{
    public interface IAgreementPdfService
    {
        void Generate(string templatePdfPath, string outputPdfPath, EquipmentAgreementPdfData data);
    }
}