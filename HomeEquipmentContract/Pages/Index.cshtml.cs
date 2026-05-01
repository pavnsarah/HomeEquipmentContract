using HomeEquipmentContract.Models;
using HomeEquipmentContract.Services.Excel;
using HomeEquipmentContract.Services.Interfaces; // <-- add this
using HomeEquipmentContract.Services.Pdf;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using HomeEquipmentContract.Mappings;

namespace HomeEquipmentContract.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IWebHostEnvironment _env;
        private readonly IWfhInventoryExcelReaderService _excelReader;
        private readonly IAgreementPdfService _pdfService;
        private readonly IEmailService _emailService;

        public IndexModel(
            IWebHostEnvironment env,
            IWfhInventoryExcelReaderService excelReader,
            IAgreementPdfService pdfService,
            IEmailService emailService)
        {
            _env = env;
            _excelReader = excelReader;
            _pdfService = pdfService;
            _emailService = emailService;
        }

        [BindProperty]
        [Required]
        [EmailAddress]
        public string? EmailAddress { get; set; }

        [BindProperty]
        public string? Position { get; set; }   // optional input if not in Excel

        [BindProperty]
        public string? ManagerName { get; set; } // optional input if not in Excel

        public string? Message { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            string excelPath = Path.Combine(_env.ContentRootPath, "Data", "ConvertToPDFWFHInventoryForm.xlsx");
            string templatePdfPath = Path.Combine(_env.ContentRootPath, "Templates", "EA_Form_FY2026.pdf");
            string outputFolder = Path.Combine(_env.ContentRootPath, "OutputFiles");

            Directory.CreateDirectory(outputFolder);

            var row = _excelReader.GetByEmail(excelPath, EmailAddress!);
            if (row == null)
            {
                ModelState.AddModelError(string.Empty, "No record found for that email address.");
                return Page();
            }
            
            var pdfData = WfhMapping.ToAgreementPdf(
                row,
                Position ?? "");
            
            

            string fileName = $"{SanitizeFileName(row.Name)}_EquipmentAgreement.pdf";
            string outputPath = Path.Combine(outputFolder, fileName);

            _pdfService.Generate(templatePdfPath, outputPath, pdfData);


            byte[] bytes = System.IO.File.ReadAllBytes(outputPath);
            return File(bytes, "application/pdf", fileName);
        }

        private static string SanitizeFileName(string name)
        {
            
            foreach (char c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            return name;
        }
    }
}