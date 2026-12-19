using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using iText.Bouncycastle.Crypto;
using iText.Bouncycastle.X509;
using iText.Commons.Bouncycastle.Cert;
using iText.Commons.Bouncycastle.Crypto;
using iText.Forms.Form.Element;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Crypto;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using iText.Kernel.Pdf.Event;
using iText.Kernel.Pdf.Extgstate;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Signatures;
using ITextLearningStudio.Models;
using Org.BouncyCastle.Pkcs;

namespace ITextLearningStudio.Services;

public class RichTextPdfService
{
    private readonly FontService _fonts;
    private readonly CertGeneratorService _certs;
    private readonly string _signatureImagePath;

    public RichTextPdfService(FontService fonts, CertGeneratorService certs, IWebHostEnvironment env)
    {
        _fonts = fonts;
        _certs = certs;
        _signatureImagePath = System.IO.Path.Combine(env.ContentRootPath, "Assets", "Images", "signature.png");
    }

    public byte[] GeneratePdf(RichTextPdfRequest request)
    {
        var opts = request.Options ?? new PdfOptions();
        using var baseMs = new MemoryStream();

        var writerProps = new WriterProperties();
        if (opts.EnableEncrypt)
        {
            var userPwd = Encoding.UTF8.GetBytes(string.IsNullOrWhiteSpace(opts.UserPassword) ? "1234" : opts.UserPassword);
            var ownerPwd = Encoding.UTF8.GetBytes(string.IsNullOrWhiteSpace(opts.OwnerPassword) ? "admin1234" : opts.OwnerPassword);
            writerProps.SetStandardEncryption(
                userPwd,
                ownerPwd,
                EncryptionConstants.ALLOW_PRINTING,
                EncryptionConstants.ENCRYPTION_AES_256
            );
        }

        using (var writer = new PdfWriter(baseMs, writerProps))
        using (var pdf = new PdfDocument(writer))
        {
            var regular = _fonts.CreateRegular();
            var bold = _fonts.CreateBold();
            var italic = _fonts.CreateItalic();
            var boldItalic = _fonts.CreateBoldItalic();

            bool hasHeaderFooter = !string.IsNullOrWhiteSpace(opts.HeaderText)
                || !string.IsNullOrWhiteSpace(opts.FooterText)
                || opts.ShowPageNumbers;

            if (hasHeaderFooter || !string.IsNullOrWhiteSpace(opts.WatermarkText))
            {
                pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new PageDecorationHandler(
                    regular,
                    bold,
                    opts.HeaderText,
                    opts.FooterText,
                    opts.ShowPageNumbers,
                    opts.WatermarkText
                ));
            }

            using var doc = new Document(pdf, PageSize.A4);
            doc.SetMargins(hasHeaderFooter ? 60 : 40, 40, hasHeaderFooter ? 60 : 40, 40);
            doc.SetFont(regular).SetFontSize(13);

            if (request.Blocks == null || request.Blocks.Count == 0)
            {
                doc.Add(new Paragraph("สวัสดี iText Core 9.8.2! พิมพ์ข้อความในช่องด้านขวาแล้วกดปุ่มรันได้เลยครับ")
                    .SetFont(regular)
                    .SetFontSize(14));
            }
            else
            {
                foreach (var block in request.Blocks)
                {
                    RenderBlock(doc, block, regular, bold, italic, boldItalic);
                }
            }
        }

        var pdfBytes = baseMs.ToArray();

        if (opts.EnableSign)
        {
            pdfBytes = SignPdf(pdfBytes, opts);
        }

        return pdfBytes;
    }

    private void RenderBlock(Document doc, RichTextBlock block, PdfFont regular, PdfFont bold, PdfFont italic, PdfFont boldItalic)
    {
        var alignment = ParseAlignment(block.Align);

        if (block.Type.Equals("table", StringComparison.OrdinalIgnoreCase) && block.TableRows is { Count: > 0 })
        {
            int cols = block.TableRows.Max(r => r.Count);
            if (cols <= 0) return;

            var table = new Table(UnitValue.CreatePercentArray(cols)).UseAllAvailableWidth().SetMarginTop(8).SetMarginBottom(10);
            for (int r = 0; r < block.TableRows.Count; r++)
            {
                var row = block.TableRows[r];
                for (int c = 0; c < cols; c++)
                {
                    var textVal = c < row.Count ? row[c] : string.Empty;
                    var cell = new Cell()
                        .SetPadding(6)
                        .Add(new Paragraph(textVal).SetFont(r == 0 ? bold : regular).SetFontSize(12));
                    if (r == 0)
                    {
                        cell.SetBackgroundColor(new DeviceRgb(30, 41, 59)).SetFontColor(ColorConstants.WHITE);
                        table.AddHeaderCell(cell);
                    }
                    else
                    {
                        if (r % 2 == 0) cell.SetBackgroundColor(new DeviceRgb(248, 250, 252));
                        table.AddCell(cell);
                    }
                }
            }
            doc.Add(table);
            return;
        }

        var p = new Paragraph().SetTextAlignment(alignment).SetMarginBottom(6);

        if (block.Type.Equals("heading", StringComparison.OrdinalIgnoreCase))
        {
            float headingSize = block.HeadingLevel switch
            {
                1 => 22f,
                2 => 18f,
                3 => 15f,
                _ => 16f
            };
            p.SetFont(bold).SetFontSize(headingSize).SetMarginTop(10).SetMarginBottom(6);
        }

        if (block.Type.Equals("list", StringComparison.OrdinalIgnoreCase))
        {
            p.SetMarginLeft(18);
            p.Add(new Text("• ").SetFont(bold));
        }

        if (block.Runs == null || block.Runs.Count == 0)
        {
            p.Add(new Text(" "));
        }
        else
        {
            foreach (var run in block.Runs)
            {
                var t = new Text(run.Text ?? string.Empty);
                var font = (run.Bold || block.Type == "heading", run.Italic) switch
                {
                    (true, true) => boldItalic,
                    (true, false) => bold,
                    (false, true) => italic,
                    _ => regular
                };
                t.SetFont(font);

                if (run.FontSize.HasValue && run.FontSize.Value > 0)
                    t.SetFontSize(run.FontSize.Value);

                if (run.Underline)
                    t.SetUnderline();

                if (!string.IsNullOrWhiteSpace(run.Color) && TryParseColor(run.Color, out var fg))
                    t.SetFontColor(fg);

                if (!string.IsNullOrWhiteSpace(run.Background) && TryParseColor(run.Background, out var bg))
                    t.SetBackgroundColor(bg);

                p.Add(t);
            }
        }

        if (block.Type.Equals("div", StringComparison.OrdinalIgnoreCase))
        {
            var div = new Div()
                .SetPadding(10)
                .SetMarginTop(6)
                .SetMarginBottom(8)
                .SetBorder(new SolidBorder(
                    TryParseColor(block.BorderColor, out var bc) ? bc : new DeviceRgb(59, 130, 246), 1.5f))
                .SetBackgroundColor(
                    TryParseColor(block.BackgroundColor, out var bgc) ? bgc : new DeviceRgb(239, 246, 255));
            div.Add(p);
            doc.Add(div);
        }
        else
        {
            doc.Add(p);
        }
    }

    private byte[] SignPdf(byte[] inputPdf, PdfOptions opts)
    {
        byte[] p12Bytes;
        string p12Password;

        if (!string.IsNullOrWhiteSpace(opts.CustomP12Base64))
        {
            p12Bytes = Convert.FromBase64String(opts.CustomP12Base64);
            p12Password = opts.CustomP12Password ?? string.Empty;
        }
        else
        {
            p12Bytes = _certs.GetDemoP12Bytes();
            p12Password = _certs.DemoP12Password;
        }

        using var p12Stream = new MemoryStream(p12Bytes);
        var store = new Pkcs12StoreBuilder().Build();
        store.Load(p12Stream, p12Password.ToCharArray());
        string? alias = null;
        foreach (string a in store.Aliases)
        {
            if (store.IsKeyEntry(a))
            {
                alias = a;
                break;
            }
        }

        if (alias == null)
            throw new InvalidOperationException("ไม่พบ Private Key ในไฟล์ .p12 ที่ระบุ");

        IPrivateKey privateKey = new PrivateKeyBC(store.GetKey(alias).Key);
        var certChain = store.GetCertificateChain(alias);
        IX509Certificate[] chain = certChain
            .Select(c => (IX509Certificate)new X509CertificateBC(c.Certificate))
            .ToArray();

        var readerProps = new ReaderProperties();
        if (opts.EnableEncrypt)
        {
            var ownerPwd = Encoding.UTF8.GetBytes(string.IsNullOrWhiteSpace(opts.OwnerPassword) ? "admin1234" : opts.OwnerPassword);
            readerProps.SetPassword(ownerPwd);
        }

        using var readerMs = new MemoryStream(inputPdf);
        using var signedMs = new MemoryStream();
        using var reader = new PdfReader(readerMs, readerProps);
        var signer = new PdfSigner(reader, signedMs, new StampingProperties().UseAppendMode());

        var reason = string.IsNullOrWhiteSpace(opts.SignReason) ? "ยืนยันความถูกต้องเอกสาร (iText 9.8.2)" : opts.SignReason;
        var location = string.IsNullOrWhiteSpace(opts.SignLocation) ? "Bangkok, Thailand" : opts.SignLocation;
        var signerName = string.IsNullOrWhiteSpace(opts.SignerName) ? "ผู้มีอำนาจลงนาม (Demo Signer)" : opts.SignerName;

        var descText = $"ลงนามโดย: {signerName}\nเหตุผล: {reason}\nสถานที่: {location}\nวันที่: {DateTime.Now:dd/MM/yyyy HH:mm}";
        var appearance = new SignatureFieldAppearance(SignerProperties.IGNORED_ID)
            .SetFont(_fonts.CreateRegular())
            .SetFontSize(9f);

        if (File.Exists(_signatureImagePath))
        {
            appearance.SetContent(descText, ImageDataFactory.Create(_signatureImagePath));
        }
        else
        {
            appearance.SetContent(descText);
        }

        var signerProps = new SignerProperties()
            .SetFieldName("DigitalSignature1")
            .SetReason(reason)
            .SetLocation(location)
            .SetContact("contact@itextstudio.dev")
            .SetPageRect(new Rectangle(270, 45, 285, 80))
            .SetPageNumber(1)
            .SetSignatureAppearance(appearance);

        signer.SetSignerProperties(signerProps);

        IExternalDigest digest = new BouncyCastleDigest();
        IExternalSignature pks = new PrivateKeySignature(privateKey, DigestAlgorithms.SHA256);
        signer.SignDetached(digest, pks, chain, null, null, null, 0, PdfSigner.CryptoStandard.CMS);

        return signedMs.ToArray();
    }

    public string GenerateEquivalentCSharpCode(RichTextPdfRequest request)
    {
        var opts = request.Options ?? new PdfOptions();
        var sb = new StringBuilder();
        sb.AppendLine("// โค้ด C# (iText Core 9.8.2) ที่สร้างอัตโนมัติจาก Rich Text Editor");
        sb.AppendLine("using iText.Kernel.Colors;");
        sb.AppendLine("using iText.Kernel.Font;");
        sb.AppendLine("using iText.Kernel.Geom;");
        sb.AppendLine("using iText.Kernel.Pdf;");
        sb.AppendLine("using iText.Layout;");
        sb.AppendLine("using iText.Layout.Element;");
        sb.AppendLine("using iText.Layout.Properties;");
        sb.AppendLine();
        sb.AppendLine("var ms = new MemoryStream();");

        if (opts.EnableEncrypt)
        {
            sb.AppendLine("var writerProps = new WriterProperties().SetStandardEncryption(");
            sb.AppendLine($"    System.Text.Encoding.UTF8.GetBytes(\"{Escape(opts.UserPassword ?? "1234")}\"),");
            sb.AppendLine($"    System.Text.Encoding.UTF8.GetBytes(\"{Escape(opts.OwnerPassword ?? "admin1234")}\"),");
            sb.AppendLine("    EncryptionConstants.ALLOW_PRINTING,");
            sb.AppendLine("    EncryptionConstants.ENCRYPTION_AES_256);");
            sb.AppendLine("using (var writer = new PdfWriter(ms, writerProps))");
        }
        else
        {
            sb.AppendLine("using (var writer = new PdfWriter(ms))");
        }

        sb.AppendLine("using (var pdf = new PdfDocument(writer))");
        sb.AppendLine("using (var doc = new Document(pdf, PageSize.A4))");
        sb.AppendLine("{");
        sb.AppendLine("    var fontRegular = CreateThaiFont();");
        sb.AppendLine("    var fontBold = CreateThaiBoldFont();");
        sb.AppendLine("    var fontItalic = CreateThaiItalicFont();");
        sb.AppendLine("    doc.SetFont(fontRegular).SetFontSize(13);");
        sb.AppendLine();

        int idx = 1;
        foreach (var block in request.Blocks ?? new List<RichTextBlock>())
        {
            if (block.Type == "table" && block.TableRows is { Count: > 0 })
            {
                int cols = block.TableRows.Max(r => r.Count);
                sb.AppendLine($"    var table{idx} = new Table(UnitValue.CreatePercentArray({cols})).UseAllAvailableWidth();");
                for (int r = 0; r < block.TableRows.Count; r++)
                {
                    foreach (var cellText in block.TableRows[r])
                    {
                        var method = r == 0 ? "AddHeaderCell" : "AddCell";
                        sb.AppendLine($"    table{idx}.{method}(new Cell().Add(new Paragraph(\"{Escape(cellText)}\")));");
                    }
                }
                sb.AppendLine($"    doc.Add(table{idx});");
                idx++;
                continue;
            }

            var alignEnum = block.Align?.ToLowerInvariant() switch
            {
                "center" => "TextAlignment.CENTER",
                "right" => "TextAlignment.RIGHT",
                "justify" => "TextAlignment.JUSTIFIED",
                _ => "TextAlignment.LEFT"
            };

            sb.AppendLine($"    var p{idx} = new Paragraph().SetTextAlignment({alignEnum});");
            foreach (var run in block.Runs)
            {
                var fontVar = (run.Bold || block.Type == "heading") ? "fontBold" : (run.Italic ? "fontItalic" : "fontRegular");
                var chain = new StringBuilder($"new Text(\"{Escape(run.Text)}\").SetFont({fontVar})");
                if (run.FontSize.HasValue) chain.Append($".SetFontSize({run.FontSize.Value}f)");
                if (run.Underline) chain.Append(".SetUnderline()");
                if (!string.IsNullOrWhiteSpace(run.Color) && TryParseColorRgb(run.Color, out int r, out int g, out int b))
                    chain.Append($".SetFontColor(new DeviceRgb({r}, {g}, {b}))");
                sb.AppendLine($"    p{idx}.Add({chain});");
            }

            if (block.Type == "div")
            {
                sb.AppendLine($"    doc.Add(new Div().SetPadding(10).SetBackgroundColor(new DeviceRgb(239, 246, 255)).Add(p{idx}));");
            }
            else
            {
                sb.AppendLine($"    doc.Add(p{idx});");
            }
            idx++;
        }

        sb.AppendLine("}");
        sb.AppendLine("return ms.ToArray();");
        return sb.ToString();
    }

    private static string Escape(string? value) =>
        (value ?? string.Empty).Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n");

    private static TextAlignment ParseAlignment(string? align) => align?.ToLowerInvariant() switch
    {
        "center" => TextAlignment.CENTER,
        "right" => TextAlignment.RIGHT,
        "justify" => TextAlignment.JUSTIFIED,
        _ => TextAlignment.LEFT
    };

    private static bool TryParseColor(string? colorStr, out Color color)
    {
        if (TryParseColorRgb(colorStr, out int r, out int g, out int b))
        {
            color = new DeviceRgb(r, g, b);
            return true;
        }
        color = ColorConstants.BLACK;
        return false;
    }

    private static bool TryParseColorRgb(string? colorStr, out int r, out int g, out int b)
    {
        r = g = b = 0;
        if (string.IsNullOrWhiteSpace(colorStr)) return false;
        colorStr = colorStr.Trim();

        if (colorStr.StartsWith("#") && colorStr.Length == 7)
        {
            if (int.TryParse(colorStr.Substring(1, 2), NumberStyles.HexNumber, null, out r) &&
                int.TryParse(colorStr.Substring(3, 2), NumberStyles.HexNumber, null, out g) &&
                int.TryParse(colorStr.Substring(5, 2), NumberStyles.HexNumber, null, out b))
                return true;
        }

        var match = Regex.Match(colorStr, @"rgb\(\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)\s*\)");
        if (match.Success)
        {
            r = int.Parse(match.Groups[1].Value);
            g = int.Parse(match.Groups[2].Value);
            b = int.Parse(match.Groups[3].Value);
            return true;
        }

        return false;
    }

    private sealed class PageDecorationHandler : AbstractPdfDocumentEventHandler
    {
        private readonly PdfFont _regular;
        private readonly PdfFont _bold;
        private readonly string? _header;
        private readonly string? _footer;
        private readonly bool _showPageNumbers;
        private readonly string? _watermark;

        public PageDecorationHandler(PdfFont regular, PdfFont bold, string? header, string? footer, bool showPageNumbers, string? watermark)
        {
            _regular = regular;
            _bold = bold;
            _header = header;
            _footer = footer;
            _showPageNumbers = showPageNumbers;
            _watermark = watermark;
        }

        protected override void OnAcceptedEvent(AbstractPdfDocumentEvent currentEvent)
        {
            var docEvent = (PdfDocumentEvent)currentEvent;
            var pdfDoc = docEvent.GetDocument();
            var page = docEvent.GetPage();
            var pageSize = page.GetPageSize();
            int pageNumber = pdfDoc.GetPageNumber(page);

            var pdfCanvas = new PdfCanvas(page.NewContentStreamAfter(), page.GetResources(), pdfDoc);

            if (!string.IsNullOrWhiteSpace(_header))
            {
                using var headerCanvas = new Canvas(pdfCanvas, pageSize);
                headerCanvas.SetFont(_bold).SetFontSize(10).SetFontColor(new DeviceRgb(100, 116, 139));
                headerCanvas.ShowTextAligned(_header, pageSize.GetWidth() / 2, pageSize.GetTop() - 28, TextAlignment.CENTER);
            }

            if (!string.IsNullOrWhiteSpace(_footer) || _showPageNumbers)
            {
                using var footerCanvas = new Canvas(pdfCanvas, pageSize);
                footerCanvas.SetFont(_regular).SetFontSize(9).SetFontColor(new DeviceRgb(100, 116, 139));
                if (!string.IsNullOrWhiteSpace(_footer))
                    footerCanvas.ShowTextAligned(_footer, 40, 24, TextAlignment.LEFT);
                if (_showPageNumbers)
                    footerCanvas.ShowTextAligned($"หน้า {pageNumber}", pageSize.GetWidth() - 40, 24, TextAlignment.RIGHT);
            }

            if (!string.IsNullOrWhiteSpace(_watermark))
            {
                pdfCanvas.SaveState();
                var gs = new PdfExtGState().SetFillOpacity(0.16f);
                pdfCanvas.SetExtGState(gs);
                using var wmCanvas = new Canvas(pdfCanvas, pageSize);
                wmCanvas.SetFont(_bold).SetFontSize(54).SetFontColor(new DeviceRgb(220, 38, 38));
                wmCanvas.ShowTextAligned(
                    new Paragraph(_watermark),
                    pageSize.GetWidth() / 2,
                    pageSize.GetHeight() / 2,
                    pageNumber,
                    TextAlignment.CENTER,
                    VerticalAlignment.MIDDLE,
                    (float)(Math.PI / 4)
                );
                pdfCanvas.RestoreState();
            }
        }
    }
}
