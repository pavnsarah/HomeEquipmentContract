using System.Collections.Generic;
using System.IO;
using HomeEquipmentContract.Models;
using HomeEquipmentContract.Services.Interfaces;
using iText.Forms;
using iText.Forms.Fields;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using iText.Layout;
using iText.Layout.Properties;
using iText.Layout.Element;
using System.Linq;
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
            WriteText(canvas, data.Position, 120, 597);   // was ~160
            WriteText(canvas, data.ManagerName, 430, 597);

            // ---- Equipment table row (inside first visible row) ----
            WriteText(canvas, data.AssetTag, 90, 468);    // Asset Tag column
                                                          //WriteText(canvas, FirstLine(data.SerialNumber), 180, 468);    // Serial Number column


            var serials = SplitLines(data.SerialNumber);
            var computers = SplitLines(data.Computer);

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
                if (rowType == "dock") return +3f;

                // computer:
                // if it becomes the 2nd visible row, use a different offset
                if (rowType == "computer" && idx == 1) return +2f;

                // normal computer placement when it comes later
                if (rowType == "computer") return +5f;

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
            if (serials.Count == 0)
            {
                // If there are no serials, still show one monitor row (optional).
                // If you prefer not to show it, remove this line.
                serials.Add("");
            }

            foreach (var s in serials)
            {
                if (rowIndex >= 8) break;
                WriteRow(s, "Monitor", "1", "monitor");
            }

            if (data.IncludeDockRow && rowIndex < 8)
            {
                WriteRow("", "Dock", "1", "dock");
            }

            foreach (var c in computers)
            {
                if (rowIndex >= 8) break;
                WriteRow("", $"Computer: {c}", "1", "computer");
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

        private static string FirstLine(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";
            return text.Replace("\r\n", "\n")
                       .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                       .FirstOrDefault()?.Trim() ?? "";
        }
 
        private static void WriteTextCenter(LayoutCanvas canvas, string text, float x, float y)
        {
            if (string.IsNullOrWhiteSpace(text)) return;

            canvas.ShowTextAligned(text, x, y, TextAlignment.CENTER);
        }

        private static void SetFieldIfExists(IDictionary<string, PdfFormField> fields, string fieldName, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return;

            if (fields.TryGetValue(fieldName, out var field))
            {
                try
                {
                    field.SetValue(value);
                }
                catch
                {
                    // Ignore if field type doesn't accept text (e.g., signature field)
                }
            }
        }

        private static void WriteText(LayoutCanvas canvas, string text, float x, float y)
        {
            if (string.IsNullOrWhiteSpace(text)) return;

            canvas.ShowTextAligned(text, x, y, TextAlignment.LEFT);
        }
        private static void WriteWrappedText(LayoutCanvas canvas, string text, float x, float y, float width, float fontSize = 8)
        {
            if (string.IsNullOrWhiteSpace(text)) return;

            var p = new Paragraph(text)
                .SetFontSize(fontSize)
                .SetMargin(0)
                .SetMultipliedLeading(1.0f)
                .SetFixedPosition(x, y, width);

            canvas.Add(p);
        }
    }
}