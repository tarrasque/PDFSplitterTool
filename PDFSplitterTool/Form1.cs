using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using PdfSharp.Drawing;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace PDFSplitterTool
{
    public partial class FormPdfSplit : Form
    {
        private string percorsoPDFInput = string.Empty;

        public FormPdfSplit()
        {
            InitializeComponent();
        }

        private void btnSelezionaFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "File PDF (*.pdf)|*.pdf";
                dlg.Title = "Seleziona un file PDF da dividere";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    percorsoPDFInput = dlg.FileName;
                    lblPercorsoFile.Text = "File selezionato: " + Path.GetFileName(percorsoPDFInput);
                    txtLog.Text = "Pronto per la divisione. Clicca 'Dividi PDF'.\r\n";
                }
            }
        }

        private void btnDividiPDF_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(percorsoPDFInput) || !File.Exists(percorsoPDFInput))
            {
                MessageBox.Show("Per favore, seleziona prima un file PDF valido.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtLog.Clear();
            string intervalliUtente = txtIntervalli.Text.Trim();

            try
            {
                int totalPages;
                using (var temp = PdfReader.Open(percorsoPDFInput, PdfDocumentOpenMode.Import))
                    totalPages = temp.PageCount;

                txtLog.AppendText($"Documento caricato. Totale pagine: {totalPages}\r\n");

                var userRanges = ParsePageRanges(intervalliUtente, totalPages);
                var finalRanges = GenerateSplitRanges(userRanges, totalPages);

                string dirOut = Path.Combine(Path.GetDirectoryName(percorsoPDFInput), "Split_Output_Custom");
                Directory.CreateDirectory(dirOut);

                txtLog.AppendText($"Inizio la divisione in {finalRanges.Count} file(s)...\r\n");

                for (int i = 0; i < finalRanges.Count; i++)
                {
                    var range = finalRanges[i];
                    string nomeBase = Path.GetFileNameWithoutExtension(percorsoPDFInput);
                    string suffix = range.StartPage == range.EndPage
                        ? $"Pagina_{range.StartPage}"
                        : $"Pagine_{range.StartPage}_a_{range.EndPage}";
                    string outPath = Path.Combine(dirOut, $"{nomeBase}_{suffix}.pdf");

                    // Reopen the original for this range, create output, save and dispose before next iteration.
                    SaveRangeByDrawing(percorsoPDFInput, range, outPath);

                    txtLog.AppendText($"Creato file {i + 1}/{finalRanges.Count}: {suffix}\r\n");
                }

                txtLog.AppendText("\r\n✅ SUDDIVISIONE COMPLETATA!");
                txtLog.AppendText($"\r\nI file sono stati salvati in: {dirOut}");
                System.Diagnostics.Process.Start("explorer.exe", dirOut);
            }
            catch (Exception ex)
            {
                txtLog.AppendText($"\r\n❌ ERRORE durante la divisione: {ex.Message}");
            }
        }

        // Draw pages from source into a new document (reopening source for each call)
        private void SaveRangeByDrawing(string sourcePath, PageRange range, string outPath)
        {
            // Open source to read page sizes and (optionally) metadata
            using (var fs = new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var srcDoc = PdfReader.Open(fs, PdfDocumentOpenMode.Import))
            using (var outDoc = new PdfDocument())
            {
                outDoc.Info.Title = srcDoc.Info != null ? srcDoc.Info.Title : string.Empty;

                for (int p = range.StartPage - 1; p <= range.EndPage - 1; p++)
                {
                    var srcPage = srcDoc.Pages[p];

                    // create new page with same dimensions
                    PdfPage newPage = outDoc.AddPage();
                    newPage.Width = srcPage.Width;
                    newPage.Height = srcPage.Height;

                    // create XPdfForm from file and draw the specific page
                    // create a fresh XPdfForm instance per page to avoid shared state
                    using (var form = XPdfForm.FromFile(sourcePath))
                    {
                        form.PageNumber = p + 1; // 1-based
                        using (var gfx = XGraphics.FromPdfPage(newPage))
                        {
                            gfx.DrawImage(form, 0, 0, newPage.Width.Point, newPage.Height.Point);
                        }
                    }
                }

                // Save and let using/GC release everything before next iteration
                outDoc.Save(outPath);
            }

            // Small delay/GC recommended in rare cases; keep minimal
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        private List<PageRange> ParsePageRanges(string input, int maxPages)
        {
            var ranges = new List<PageRange>();
            if (string.IsNullOrWhiteSpace(input)) return ranges;

            var parts = input.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var raw in parts)
            {
                var part = raw.Trim();
                if (part.Contains("-"))
                {
                    var pp = part.Split('-');
                    if (pp.Length == 2 && int.TryParse(pp[0].Trim(), out int s) && int.TryParse(pp[1].Trim(), out int e))
                    {
                        if (s > 0 && e <= maxPages && s <= e) ranges.Add(new PageRange { StartPage = s, EndPage = e });
                    }
                }
                else if (int.TryParse(part, out int page))
                {
                    if (page > 0 && page <= maxPages) ranges.Add(new PageRange { StartPage = page, EndPage = page });
                }
            }
            return ranges;
        }

        private List<PageRange> GenerateSplitRanges(List<PageRange> userRanges, int totalPages)
        {
            var result = new List<PageRange>();
            var covered = new HashSet<int>();

            foreach (var r in userRanges)
            {
                result.Add(r);
                for (int i = r.StartPage; i <= r.EndPage; i++) covered.Add(i);
            }

            for (int i = 1; i <= totalPages; i++)
                if (!covered.Contains(i)) result.Add(new PageRange { StartPage = i, EndPage = i });

            return result.OrderBy(r => r.StartPage).ToList();
        }
    }
}