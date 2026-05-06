using HomeEquipmentContract.Models;
using HomeEquipmentContract.Services.Interfaces;
using iText.Forms;
using iText.Forms.Fields;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using iText.Layout.Properties;
// Alias to avoid Canvas ambiguity with OpenXML
using LayoutCanvas = iText.Layout.Canvas;

namespace HomeEquipmentContract.Services.Pdf
{
    public class ITextAgreementPdfService : IAgreementPdfService
    {
        public void Generate(string templatePdfPath, string outputPdfPath, EquipmentAgreementPdfData data)
        {
            // Ensure output folder exists
            var outputDir = System.IO.Path.GetDirectoryName(outputPdfPath);
            if (!string.IsNullOrWhiteSpace(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            using var reader = new PdfReader(templatePdfPath);
            using var writer = new PdfWriter(outputPdfPath);
            using var pdfDoc = new PdfDocument(reader, writer);
            // Get AcroForm
            var form = PdfAcroForm.GetAcroForm(pdfDoc, true);

            // iText 9: use GetAllFormFields() (GetFormFields() was changed/replaced)
            IDictionary<string, PdfFormField> fields = form.GetAllFormFields();

            // Fill only fields you want
            //SetFieldIfExists(fields, "Employee Sign Date", data.EmployeeDate);

            // Leave Manager Date blank (as requested)
            // SetFieldIfExists(fields, "Manager Sign Date", data.ManagerDate);

            var page = pdfDoc.GetFirstPage();
            var pdfCanvas = new PdfCanvas(page);
            var pageSize = page.GetPageSize();

            using var canvas = new LayoutCanvas(pdfCanvas, pageSize);

            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            canvas.SetFont(font).SetFontSize(10);

            // ---- Top section (adjust if needed by +/- 5 to 15) ----
            // ---- Top section ----
            // ---- Top section ----
            // ---- Top section (move text a bit LEFT and UP from underline) ----
            // ---- Top section (slightly above underline) ----
            WriteText(canvas, data.EmployeeName, 120, 638);   // was ~155
            var today = DateTime.Now.ToString("MM/dd/yyyy"); // 02/27/2026
            WriteText(canvas, today, 430, 638);
            WriteText(canvas, data.Position, 120, 597);   // was ~160
            WriteText(canvas, data.ManagerName, 430, 597);

            // ---- Equipment table row (inside first visible row) ----
            WriteText(canvas, data.AssetTag, 90, 468);    // Asset Tag column
                                                          //WriteText(canvas, FirstLine(data.SerialNumber), 180, 468);    // Serial Number column


            var serials = SplitLines(data.SerialNumber);
            var computers = SplitLines(data.Computer);
            var computerCoas = SplitLines(data.ComputerCOA);

            int rowIndex = 0;

            float startY = 511f;
            float rowStep = 17f;
            const float textOffset = 2f; // tune 1f–3f

            float GetRowY(int idx)
            {
                return startY - (idx * rowStep) + textOffset;
            }

            float GetRowDelta(int idx, string rowType)
            {
                // first monitor: move a little down
                if (rowType == "monitor" && idx == 0) return -2f;

                // second monitor: looks fine
                if (rowType == "monitor" && idx == 1) return 0f;

                // dock: little up
                if (rowType == "dock")
                {
                    if (serials.Count == 0)
                        return -2f; // if no monitors, dock is first row, move it up a bit
                    else
                        return +3f;
                }
                // computer:
                // if it becomes the 2nd visible row, use a different offset
                if (rowType == "computer" && idx == 0) return -2f;

                else if (rowType == "computer" && idx == 1) return +2f;

                // normal computer placement when it comes later
                else if (rowType == "computer") return +5f;

                return 0f;
            }

            // helper to write a single row
            void WriteRow(string serialValue, string descValue, string qtyValue, string rowType)
            {
                if (rowIndex >= 8) return;

                float y = GetRowY(rowIndex) + GetRowDelta(rowIndex, rowType);

                WriteText(canvas, serialValue ?? "", 112, y);
                WriteText(canvas, descValue ?? "", 350, y);
                WriteTextCenter(canvas, qtyValue ?? "", 522, y);

                rowIndex++;
            }

            // 1) Monitor rows (one per serial/tag)
            if (serials.Count > 0 )
            {
                foreach (var s in serials)
                {
                    if (rowIndex >= 8) break;
                    WriteRow(s, "Monitor", "1", "monitor");
                }
            }

            if (data.IncludeDockRow && rowIndex < 8)
            {
                if (serials.Count == 0)
                {
                    WriteRow("", "Dock", "1", "dock");

                }
                else
                {
                    WriteRow("", "Dock", "1", "dock");
                }
            }

            for (int i = 0; i < computers.Count && rowIndex < 8; i++)
            {
                string comp = computers[i];

               
                string coa =
                    computerCoas.Count == computers.Count ? computerCoas[i] :
                    computerCoas.Count == 1 ? computerCoas[0] :
                    "";

         
                WriteRow(coa, $"Computer: {comp}", "1", "computer");
            }

        }
        private static List<string> SplitLines(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new List<string>();

            return text
                .Replace("\r\n", "\n")
                .Replace(",", "\n")
                .Replace(";", "\n")
                .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToList();
        }
        private static void WriteTextCenter(LayoutCanvas canvas, string text, float x, float y)
        {
            if (string.IsNullOrWhiteSpace(text)) return;

            canvas.ShowTextAligned(text, x, y, TextAlignment.CENTER);
        }
        private static void WriteText(LayoutCanvas canvas, string text, float x, float y)
        {
            if (string.IsNullOrWhiteSpace(text)) return;

            canvas.ShowTextAligned(text, x, y, TextAlignment.LEFT);
        }
    }
}