using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using be.kip.Application.Service.Interfaces;
using Microsoft.Extensions.Logging;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace be.kip.Application.Service
{
    public class PdfReaderService : IPdfReaderService
    {
        private readonly ILogger<PdfReaderService> _logger;

        public PdfReaderService(ILogger<PdfReaderService> logger)
        {
            _logger = logger;
        }

        public async Task<PdfDecisionInfo> ExtractDecisionInfoAsync(Stream pdfStream)
        {
            try
            {
                var decisionInfo = new PdfDecisionInfo();

                await Task.Run(() =>
                {
                    var sb = new StringBuilder();
                    var firstPage = "";
                    using (var pdf = PdfDocument.Open(pdfStream))
                    {
                        foreach (var page in pdf.GetPages())
                        {
                            // Sayfadaki tüm kelimeleri al
                            var words = page.GetWords().ToList();

                            // Sayfadaki kelimeleri Y koordinatına göre satırlara grupla
                            var lineGroups = words
                                .GroupBy(w => Math.Round(w.BoundingBox.Bottom, 1))   // Y koordinatında yakın olanlar aynı satır
                                .OrderByDescending(g => g.Key);                       // Sayfanın üstünden aşağıya sırala

                            foreach (var line in lineGroups)
                            {
                                // Satır içindeki kelimeleri soldan sağa sırala
                                var orderedWords = line.OrderBy(w => w.BoundingBox.Left);

                                foreach (var word in orderedWords)
                                {
                                    sb.Append(word.Text);
                                    sb.Append(' ');
                                }

                                sb.AppendLine();
                            }
                            if (firstPage == "")
                            {
                                firstPage = sb.ToString().Trim();
                            }
                            sb.AppendLine();  // Sayfa arası boşluk
                        }
                    }

                    var text = sb.ToString().Trim();

                    // Extract işlemleri
                    decisionInfo.DecisionDate = ExtractDecisionDate(firstPage);
                    decisionInfo.DecisionNo = ExtractDecisionNo(firstPage);
                    decisionInfo.Tenderer = ExtractTenderer(firstPage);
                    decisionInfo.CourtDate = ExtractCourtDate(firstPage);
                    decisionInfo.Content = text;
                });

                return decisionInfo;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading PDF stream");
                return new PdfDecisionInfo();
            }
        }


        private string ExtractDecisionDate(string text)
        {
            try
            {
                // Pattern for various date formats including "KararTarihi : 01/22/2020"
                var patterns = new[]
                {
                    // Standard format with space: "Karar Tarihi : 04.01.2024"
                    @"Karar\s+Tarihi\s*:\s*(\d{2}\.\d{2}\.\d{4})",
                    @"KARAR\s+TARİHİ\s*:\s*(\d{2}\.\d{2}\.\d{4})",
                    
                    // Format without space: "KararTarihi : 01/22/2020"
                    @"KararTarihi\s*:\s*(\d{2}/\d{2}/\d{4})",
                    @"KARARTARIHI\s*:\s*(\d{2}/\d{2}/\d{4})",
                    @"KararTarihi\s*:\s*(\d{2}\.\d{2}\.\d{4})",
                    @"KARARTARIHI\s*:\s*(\d{2}\.\d{2}\.\d{4})",
                    
                    // Standard format with slash: "Karar Tarihi : 04/01/2024"
                    @"Karar\s+Tarihi\s*:\s*(\d{2}/\d{2}/\d{4})",
                    @"KARAR\s+TARİHİ\s*:\s*(\d{2}/\d{2}/\d{4})",
                    
                    // English format
                    @"Decision\s+Date\s*:\s*(\d{2}\.\d{2}\.\d{4})",
                    @"Decision\s+Date\s*:\s*(\d{2}/\d{2}/\d{4})"
                };

                foreach (var pattern in patterns)
                {
                    var match = Regex.Match(text, pattern, RegexOptions.IgnoreCase);
                    if (match.Success)
                    {
                        return match.Groups[1].Value.Trim();
                    }
                }

                return "";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extracting decision date from text");
                return "";
            }
        }

        private string ExtractDecisionNo(string text)
        {
            try
            {
                // Pattern for various decision number formats
                var patterns = new[]
                {
                    // Standard format with space: "Karar No : 2024/UM.I-10"
                    @"Karar\s+No\s*:\s*([^\n\r]+)",
                    @"KARAR\s+NO\s*:\s*([^\n\r]+)",
                    @"Karar\s+Numarası\s*:\s*([^\n\r]+)",
                    
                    // Format without space: "KararNo : 2024/UM.I-10"
                    @"KararNo\s*:\s*([^\n\r]+)",
                    @"KARARNO\s*:\s*([^\n\r]+)",
                    @"KararNumarası\s*:\s*([^\n\r]+)",
                    
                    // English format
                    @"Decision\s+No\s*:\s*([^\n\r]+)",
                    @"Decision\s+Number\s*:\s*([^\n\r]+)"
                };

                foreach (var pattern in patterns)
                {
                    var match = Regex.Match(text, pattern, RegexOptions.IgnoreCase);
                    if (match.Success)
                    {
                        var decisionNo = match.Groups[1].Value.Trim();
                        // Clean up the extracted text (remove extra spaces, line breaks)
                        decisionNo = Regex.Replace(decisionNo, @"\s+", " ");
                        return decisionNo;
                    }
                }

                return "";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extracting decision number from text");
                return "";
            }
        }

        private string ExtractTenderer(string text)
        {
            try
            {
                var patterns = new[]
                {
                    @"İHALEYİ\s*YAPAN\s*İDARE\s*:\s*(.+)",
                    @"IHALEYI\s*YAPAN\s*IDARE\s*:\s*(.+)",
                    @"İhaleyiYapanİdare\s*:\s*(.+)",
                    @"İHALEYİYAPANİDARE\s*:\s*(.+)"
                };

                foreach (var pattern in patterns)
                {
                    var match = Regex.Match(text, pattern, RegexOptions.IgnoreCase);
                    if (match.Success)
                    {
                        var tenderer = match.Groups[1].Value.Trim();
                        // Clean up the extracted text
                        tenderer = Regex.Replace(tenderer, @"\s+", " ");
                        // Remove trailing comma if exists
                        tenderer = tenderer.TrimEnd(',');
                        // Add spaces between concatenated Turkish words
                        tenderer = AddSpacesBetweenWords(tenderer);
                        return tenderer;
                    }
                }

                return "";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extracting tenderer from text");
                return "";
            }
        }

        private string ExtractCourtDate(string text)
        {
            try
            {
                // Pattern for various court date formats
                var patterns = new[]
                {
                    @"Toplantı\s+Tarihi\s*:\s*(\d{2}\.\d{2}\.\d{4})",
                    @"TOPLANTI\s+TARİHİ\s*:\s*(\d{2}\.\d{2}\.\d{4})",
                    @"ToplantıTarihi\s*:\s*(\d{2}/\d{2}/\d{4})",
                    @"TOPLANTITARIHI\s*:\s*(\d{2}/\d{2}/\d{4})"
                };

                foreach (var pattern in patterns)
                {
                    var match = Regex.Match(text, pattern, RegexOptions.IgnoreCase);
                    if (match.Success)
                    {
                        return match.Groups[1].Value.Trim();
                    }
                }

                return "";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extracting court date from text");
                return "";
            }
        }
        private string AddSpacesBetweenWords(string text)
        {
            try
            {
                // Add space before uppercase letters that follow lowercase letters or other uppercase letters
                // This handles cases like "ElazığOrmanİşletmeMüdürlüğü" -> "Elazığ Orman İşletme Müdürlüğü"
                var result = Regex.Replace(text, @"([a-züçğıöşüÇĞIİÖŞÜ])([A-ZÇĞIİÖŞÜ])", "$1 $2");

                // Clean up any double spaces that might have been created
                result = Regex.Replace(result, @"\s+", " ");

                return result.Trim();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding spaces between words");
                return text; // Return original text if processing fails
            }
        }
    }

    public class PdfDecisionInfo
    {
        public string DecisionDate { get; set; } = "";
        public string DecisionNo { get; set; } = "";
        public string Tenderer { get; set; } = "";
        public string Content { get; set; } = "";
        public string CourtDate { get; set; } = "";
    }
}
