using System.Text;
using iText.Barcodes;
using iText.Barcodes.Qrcode;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Action;
using iText.Kernel.Pdf.Canvas;
using iText.Kernel.Pdf.Event;
using iText.Kernel.Pdf.Extgstate;
using iText.Kernel.Pdf.Navigation;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;

namespace ITextLearningStudio.Services;

/// <summary>
/// Generates the 7-slide 16:9 widescreen presentation deck natively using iText Core 9.8.2:
/// full-bleed dark slate canvas, ambient vector glows, clipped rounded cards, embedded Sarabun Thai font,
/// live app screenshot inside a macOS browser frame, interactive PDF Bookmarks, clickable URI link, and Vector QR Code.
/// </summary>
public class PresentationPdfService
{
    private readonly FontService _fonts;
    private readonly string _appPreviewPath;

    // 16:9 Widescreen Slide Dimensions (960 x 540 pt)
    private const float W = 960f;
    private const float H = 540f;

    // Theme Palette (matching ITextLearningStudio dark slate UI)
    private static readonly DeviceRgb BgDark      = new(15, 23, 42);    // #0f172a
    private static readonly DeviceRgb CardBg      = new(30, 41, 59);    // #1e293b
    private static readonly DeviceRgb CardBorder  = new(71, 85, 105);   // #475569
    private static readonly DeviceRgb TextWhite   = new(248, 250, 252); // #f8fafc
    private static readonly DeviceRgb SlateLight  = new(203, 213, 225); // #cbd5e1
    private static readonly DeviceRgb SlateMuted  = new(148, 163, 184); // #94a3b8
    private static readonly DeviceRgb Blue        = new(59, 130, 246);  // #3b82f6
    private static readonly DeviceRgb BlueLight   = new(147, 197, 253); // #93c5fd
    private static readonly DeviceRgb Green       = new(34, 197, 94);   // #22c55e
    private static readonly DeviceRgb GreenLight  = new(134, 239, 172); // #86efac
    private static readonly DeviceRgb Purple      = new(168, 85, 247);  // #a855f7
    private static readonly DeviceRgb PurpleLight = new(216, 180, 254); // #d8b4fe
    private static readonly DeviceRgb Amber       = new(245, 158, 11);  // #f59e0b
    private static readonly DeviceRgb Cyan        = new(6, 182, 212);   // #06b6d4
    private static readonly DeviceRgb Rose        = new(244, 63, 94);   // #f43f5e

    public PresentationPdfService(FontService fonts, IWebHostEnvironment env)
    {
        _fonts = fonts;
        _appPreviewPath = System.IO.Path.Combine(env.ContentRootPath, "Assets", "Images", "app-preview.png");
    }

    public byte[] GeneratePresentationPdf()
    {
        using var ms = new MemoryStream();
        var slideSize = new PageSize(W, H);

        using (var writer = new PdfWriter(ms))
        using (var pdf = new PdfDocument(writer))
        {
            pdf.GetDocumentInfo()
                .SetTitle("iText Core 9.8.2 Learning Studio — Presentation Deck")
                .SetAuthor("ITextLearningStudio")
                .SetSubject("59 Lessons, 8 Modules, 15 Quizzes & Solutions (.NET 10 / Open Source AGPL)")
                .SetCreator("iText Core 9.8.2 (.NET 10)");

            // Open Bookmarks panel automatically in PDF viewers
            pdf.GetCatalog().SetPageMode(PdfName.UseOutlines);

            // Paint full-bleed dark slate background + ambient glow on every new page
            pdf.AddEventHandler(PdfDocumentEvent.START_PAGE, new SlideBackgroundHandler());

            var regular = _fonts.CreateRegular();
            var bold = _fonts.CreateBold();
            var rootOutline = pdf.GetOutlines(false);

            // ==================== SLIDE 1: TITLE HERO ====================
            var p1 = pdf.AddNewPage(slideSize);
            AddBookmark(rootOutline, "1. iText Core 9.8.2 Learning Studio", p1, true);
            DrawChrome(pdf, p1, bold, regular, "PDF", "ITextLearningStudio", "Open Source / AGPL Free Version", GreenLight, 1);

            DrawPill(pdf, p1, bold, 48, 426, 295, 24, "iText Core 9.8.2  •  .NET 10  •  Roslyn Sandbox", Blue, BlueLight);
            DrawTextFromTop(pdf, p1, bold, 40, TextWhite, "iText Core 9.8.2", 48, 412, 860, 58, 1.1f);
            DrawTextFromTop(pdf, p1, bold, 40, BlueLight, "Learning Studio", 48, 358, 860, 58, 1.1f);
            DrawTextFromTop(pdf, p1, regular, 15.5f, SlateLight,
                "เว็บแอปพลิเคชันเรียนรู้และทดลองเขียนโค้ด C# สร้างเอกสาร PDF ภาษาไทยแบบโต้ตอบได้ทันที\nครบตั้งแต่พื้นฐานจนถึง e-Tax Invoice, PDF/UA-2 และ Post-Quantum Digital Signature",
                48, 286, 840, 82, 1.42f);

            var stats = new[]
            {
                ("59", "บทเรียนพร้อมรันจริง", BlueLight),
                ("8", "โมดูลครบทุกสายงาน", GreenLight),
                ("15", "แบบทดสอบ & เฉลย", PurpleLight),
                ("100%", "Free / AGPL ไม่ใช้ License", Amber)
            };
            for (int i = 0; i < stats.Length; i++)
            {
                float x = 48 + i * 220;
                DrawStatCard(pdf, p1, bold, regular, x, 76, 204, 102, stats[i].Item1, stats[i].Item2, stats[i].Item3);
            }

            // ==================== SLIDE 2: ARCHITECTURE ====================
            var p2 = pdf.AddNewPage(slideSize);
            AddBookmark(rootOutline, "2. Architecture & Tech Stack", p2, false);
            DrawChrome(pdf, p2, bold, regular, "PDF", "Architecture & Tech Stack", ".NET 10 + iText Core 9.8.2", BlueLight, 2);
            DrawSlideHeading(pdf, p2, bold, regular, "สถาปัตยกรรมและเทคโนโลยีหลัก",
                "รันง่ายในโปรเซสเดียว ครบทั้ง Backend API, Roslyn Compiler และ Frontend Playground");

            var archCards = new[]
            {
                (".NET 10 Minimal API", "เซิร์ฟเวอร์เดียวให้บริการทั้ง REST API และหน้าเว็บ SPA พร้อม Hot Reload ด้วย dotnet watch", Blue),
                ("iText Core 9.8.2 (Free)", "ใช้ itext 9.8.2 + itext.bouncy-castle-adapter แบบ Open Source AGPL ไม่ต้องใช้ไฟล์ License", Green),
                ("Roslyn C# Sandbox", "คอมไพล์และรันโค้ด C# จากหน้าเว็บแบบเรียลไทม์ พร้อมแสดงผลไฟล์ PDF ทันทีในเบราว์เซอร์", Purple),
                ("Monaco + Quill Editor", "รองรับทั้ง C# Code Editor แบบ VS Code และ Rich Text Editor ที่แปลงกลับเป็นโค้ด C# ได้", Amber),
                ("ภาษาไทยพร้อมใช้ทันที", "ฝังฟอนต์ Sarabun-*.ttf แบบ IDENTITY_H ครบทั้งตัวปกติ ตัวหนา และตัวเอียง", Cyan),
                ("Auto Demo Certificate", "สร้างไฟล์ demo.p12 อัตโนมัติตอนสตาร์ท พร้อมอัปโหลดใบรับรองของตัวเองเพื่อทดสอบลงนามได้", Rose)
            };
            for (int i = 0; i < archCards.Length; i++)
            {
                int col = i % 3, row = i / 3;
                float x = 48 + col * 294;
                float y = row == 0 ? 236 : 74;
                DrawAccentCard(pdf, p2, bold, regular, x, y, 276, 142, archCards[i].Item1, archCards[i].Item2, archCards[i].Item3, 14.5f, 11.2f);
            }

            // ==================== SLIDE 3: LIVE APP SHOWCASE ====================
            var p3 = pdf.AddNewPage(slideSize);
            AddBookmark(rootOutline, "3. Live Interactive Playground", p3, false);
            DrawChrome(pdf, p3, bold, regular, "PDF", "Live Interactive Playground", "หน้าจอใช้งานจริง • localhost:5088", GreenLight, 3);

            // macOS Browser Frame on Left (x=48, y=72, w=570, h=384)
            DrawBrowserScreenshot(pdf, p3, regular, 48, 74, 566, 382);

            // Right Callout Column
            DrawTextFromTop(pdf, p3, bold, 21, TextWhite, "เขียนโค้ด รันจริง", 640, 458, 275, 36, 1.1f);
            DrawTextFromTop(pdf, p3, bold, 21, BlueLight, "เห็น PDF ทันที", 640, 426, 275, 36, 1.1f);
            DrawAccentCard(pdf, p3, bold, regular, 640, 282, 272, 92, "1. ค้นหา & เลือก 59 บทเรียน",
                "แบ่งหมวดหมู่ชัดเจน 8 โมดูล พร้อมคำอธิบายภาษาไทยและปุ่มดูเฉลย", Blue, 12f, 9.2f);
            DrawAccentCard(pdf, p3, bold, regular, 640, 178, 272, 92, "2. Monaco + Fullscreen Mode",
                "รองรับคีย์ลัด Ctrl/Cmd+Enter ขยายเต็มจอได้ และมี Rich Text → C# Code", Purple, 12f, 9.2f);
            DrawAccentCard(pdf, p3, bold, regular, 640, 74, 272, 92, "3. Live Preview & Download",
                "แสดงผล PDF สดๆ ดาวน์โหลดได้ทันที พร้อมเครื่องมือ Decrypt PDF ในตัว", Green, 12f, 9.2f);

            // ==================== SLIDE 4: CURRICULUM MODULES 1-7 ====================
            var p4 = pdf.AddNewPage(slideSize);
            AddBookmark(rootOutline, "4. Core Curriculum (Modules 1–7)", p4, false);
            DrawChrome(pdf, p4, bold, regular, "PDF", "Core Curriculum (Modules 1–7)", "50 บทเรียนพื้นฐานถึงขั้นสูง", BlueLight, 4);
            DrawSlideHeading(pdf, p4, bold, regular, "หลักสูตรครบวงจร 7 โมดูลหลัก",
                "อัปเกรด API ทั้งหมดเป็น iText Core 9.8.2 เรียบร้อยแล้ว");

            var mods = new[]
            {
                ("Module 1: Typography (8 บท)", "ฟอนต์ไทย Sarabun, Text Effects, TabStops, Multi-Column และ Drop Cap", Blue),
                ("Module 2: Layout (7 บท)", "DIV, Header/Footer หน้า X จาก Y, PageSize, ใบประกาศนียบัตร และสลิปจ่ายเงินกันทับ", Cyan),
                ("Module 3: Tables (6 บท)", "Table, Column/Row/Cell, Merge Cell (rowspan/colspan), ตารางยาวหลายหน้า & Nested Table", Green),
                ("Module 4: Security (5 บท)", "Encrypt AES-256, Permissions, Decrypt, ลายน้ำเหนือ/หลังข้อความ และ Image Stamp", Amber),
                ("Module 5: Digital Sign (4 บท)", "เซ็นด้วย .p12, Multi-Sign 3 คนต่อเนื่อง, Verify และ Custom Signature Card + QR", Rose),
                ("Module 6: Media & SVG (9 บท)", "Image, Link/Bookmark, Sticky Note, QR ไทย UTF-8, Barcodes, Vector Canvas & SVG", Purple)
            };
            for (int i = 0; i < mods.Length; i++)
            {
                int col = i % 3, row = i / 3;
                float x = 48 + col * 294;
                float y = row == 0 ? 274 : 158;
                DrawAccentCard(pdf, p4, bold, regular, x, y, 276, 104, mods[i].Item1, mods[i].Item2, mods[i].Item3, 12.5f, 9.8f);
            }
            DrawAccentCard(pdf, p4, bold, regular, 48, 66, 864, 80,
                "Module 7: Advanced & Real-World Documents (11 บท)  •  ETDA e-Tax Ready",
                "AcroForm Builder, Fill & Flatten, Merge/Split, Extract Text, PDF Layers (OCG), Capstone e-Tax Invoice และมาตรฐาน PDF/A-3b",
                Blue, 13f, 10.5f);

            // ==================== SLIDE 5: MODULE 8 PART 1 ====================
            var p5 = pdf.AddNewPage(slideSize);
            AddBookmark(rootOutline, "5. Module 8: Layout & Graphics (iText 9.4–9.8)", p5, false);
            DrawChrome(pdf, p5, bold, regular, "NEW", "Module 8: What's New in iText 9.x", "Part 1 — Layout & Graphics (9.4–9.8)", PurpleLight, 5);
            DrawSlideHeading(pdf, p5, bold, regular, "ลูกเล่นใหม่ iText 9.x: Layout & Graphics",
                "ฟีเจอร์ใหม่ระดับ Modern Web Layout ที่ไม่ต้องคำนวณพิกัด Canvas เองอีกต่อไป");

            DrawAccentCard(pdf, p5, bold, regular, 48, 232, 276, 146, "30. Flexbox Layout",
                "จัดวางการ์ด KPI และป้าย Tag แบบ CSS Flexbox ด้วย FlexContainerRenderer รองรับ Row, Wrap, SpaceBetween และ Gap", Blue, 14f, 10.8f);
            DrawAccentCard(pdf, p5, bold, regular, 342, 232, 276, 146, "31. Layout Transforms",
                "หมุน ย่อ-ขยาย และเอียง Element ผ่าน Transform (.Rotate, .ScaleX, .SkewX) บน Property.TRANSFORM โดยตรง", Purple, 14f, 10.8f);
            DrawAccentCard(pdf, p5, bold, regular, 636, 232, 276, 146, "32. Radial Gradient & SVG",
                "ไล่สีวงกลมด้วย StrategyBasedRadialGradientBuilder พร้อม SVG <mask> (Soft Mask) และ rounded strokes", Amber, 14f, 10.8f);
            DrawAccentCard(pdf, p5, bold, regular, 48, 74, 422, 140, "33. Interactive Footnotes (เชิงอรรถ 2 ทาง)",
                "แทรก FootnoteAnchor + Footnote จัดวางท้ายหน้าอัตโนมัติพร้อมลิงก์คลิกกระโดดไป-กลับได้ทั้งสองทาง เหมาะสำหรับเอกสารวิชาการและสัญญา", Green, 14f, 11f);
            DrawAccentCard(pdf, p5, bold, regular, 490, 74, 422, 140, "34. Smart Page Resizer (ย่อ-ขยายหน้าอัตโนมัติ)",
                "ปรับขนาดหน้า PDF ข้ามไซซ์ (A3 → A4, A4 → A5) ด้วย PageResizer รักษาสัดส่วน (MAINTAIN_ASPECT_RATIO) และ Annotation ครบถ้วน", Cyan, 14f, 11f);

            // ==================== SLIDE 6: MODULE 8 PART 2 ====================
            var p6 = pdf.AddNewPage(slideSize);
            AddBookmark(rootOutline, "6. Module 8: Security, PDF/UA-2 & Post-Quantum", p6, false);
            DrawChrome(pdf, p6, bold, regular, "NEW", "Module 8: Security, Accessibility & PQC", "Part 2 — Enterprise Standards (9.0–9.8.2)", PurpleLight, 6);
            DrawSlideHeading(pdf, p6, bold, regular, "ลูกเล่นใหม่ iText 9.x: Security & Post-Quantum",
                "ยกระดับความปลอดภัยและการเข้าถึงเอกสารตามมาตรฐาน ISO และ NIST ล่าสุด");

            DrawAccentCard(pdf, p6, bold, regular, 48, 234, 422, 144, "35. PDF 2.0 AES-GCM & MAC Integrity",
                "เข้ารหัสตามมาตรฐาน ISO/TS 32003 (ENCRYPTION_AES_GCM) คู่กับ ISO/TS 32004 (MacProperties) ป้องกันการปลอมแปลงระดับไบต์", Blue, 14.5f, 11.2f);
            DrawAccentCard(pdf, p6, bold, regular, 490, 234, 422, 144, "36. PDF/UA-2 & WCAG Color Contrast",
                "สร้างเอกสารเข้าถึงได้ด้วย PdfUADocument (ISO 14289-2) พร้อมตรวจสอบความคมชัดคู่สี AA/AAA ด้วย ColorContrastCalculator และ WCagChecker", Green, 14.5f, 11.2f);
            DrawAccentCard(pdf, p6, bold, regular, 48, 74, 422, 144, "37. Signature Validation Module",
                "ตรวจสอบลายเซ็นแบบครบวงจรด้วย ValidatorChainBuilder และ SignatureValidator ออก ValidationReport พร้อม Log และส่งออก JSON ได้", Amber, 14.5f, 11.2f);
            DrawAccentCard(pdf, p6, bold, regular, 490, 74, 422, 144, "38. Post-Quantum Signature (ML-DSA-65)",
                "สร้างคีย์และลงนามดิจิทัลมาตรฐาน NIST FIPS 204 (MLDsaKeyPairGenerator) บน BouncyCastle 2.7 + iText 9.8.2 พร้อมรับมือยุค Quantum", Rose, 14.5f, 11.2f);

            // ==================== SLIDE 7: QUICK START + LIVE QR + CLICKABLE LINK ====================
            var p7 = pdf.AddNewPage(slideSize);
            AddBookmark(rootOutline, "7. Quick Start & GitHub Repository", p7, true);
            DrawChrome(pdf, p7, bold, regular, "PDF", "Ready to Learn & Build", "Generated 100% by iText Core 9.8.2", GreenLight, 7);

            DrawTextCentered(pdf, p7, bold, 34, TextWhite, "พร้อมใช้งานทันทีในคำสั่งเดียว", 48, 404, 864);
            DrawTextCentered(pdf, p7, regular, 15, GreenLight,
                "ผ่านการทดสอบรันจริงครบ 59/59 บทเรียน และ 15/15 เฉลย  •  ไฟล์ PDF นี้สร้างขึ้นด้วย iText Core 9.8.2 แท้ 100%",
                48, 366, 864);

            // Left: Quick Start terminal card
            DrawRoundedBox(pdf, p7, 48, 156, 636, 178, 12, CardBg, Blue, 1.2f);
            DrawTextFromTop(pdf, p7, regular, 11.5f, SlateMuted, "# โคลนและรันเซิร์ฟเวอร์ทันที (.NET 10 SDK)", 72, 314, 590, 28, 1.25f);
            DrawTextFromTop(pdf, p7, regular, 13f, BlueLight,
                "git clone https://github.com/jaturon2526/ITextLearningStudio_V9.8.2.git\ncd ITextLearningStudio_V9.8.2",
                72, 282, 590, 72, 1.38f);
            DrawTextFromTop(pdf, p7, bold, 14f, GreenLight,
                "dotnet watch run --urls http://localhost:5088",
                72, 206, 590, 36, 1.25f);

            // Right: Vector QR Code Card (scannable to GitHub!)
            DrawRoundedBox(pdf, p7, 704, 156, 208, 178, 12, CardBg, Purple, 1.2f);
            DrawRoundedBox(pdf, p7, 750, 198, 116, 116, 8, ColorConstants.WHITE, ColorConstants.WHITE, 0);
            var qrHints = new Dictionary<EncodeHintType, object>
            {
                { EncodeHintType.CHARACTER_SET, "UTF-8" },
                { EncodeHintType.ERROR_CORRECTION, ErrorCorrectionLevel.M }
            };
            var qrXObj = new BarcodeQRCode("https://github.com/jaturon2526/ITextLearningStudio_V9.8.2", qrHints)
                .CreateFormXObject(ColorConstants.BLACK, pdf);
            var qrCanvas = new PdfCanvas(p7);
            using (var qrLayout = new Canvas(qrCanvas, new Rectangle(756, 204, 104, 104)))
            {
                qrLayout.Add(new Image(qrXObj).SetWidth(104).SetHeight(104));
            }
            DrawTextCentered(pdf, p7, bold, 10.5f, SlateLight, "สแกนเปิด GitHub Repository", 704, 170, 208);

            // Clickable GitHub URI Link Pill at bottom
            var repoUrl = "https://github.com/jaturon2526/ITextLearningStudio_V9.8.2";
            DrawRoundedBox(pdf, p7, 195, 86, 570, 38, 19, CardBg, BlueLight, 1.0f);
            using (var linkCanvas = new Canvas(new PdfCanvas(p7), new Rectangle(195, 86, 570, 38)))
            {
                var link = new Link(repoUrl, PdfAction.CreateURI(repoUrl));
                link.SetFont(bold).SetFontSize(13.5f).SetFontColor(BlueLight).SetUnderline();
                linkCanvas.ShowTextAligned(new Paragraph().Add(link), 195 + 285, 86 + 19, TextAlignment.CENTER, VerticalAlignment.MIDDLE);
            }
        }

        return ms.ToArray();
    }

    private static void AddBookmark(PdfOutline root, string title, PdfPage page, bool isBold)
    {
        var item = root.AddOutline(title);
        item.AddDestination(PdfExplicitDestination.CreateFit(page));
        if (isBold) item.SetStyle(PdfOutline.FLAG_BOLD);
    }

    private static void DrawChrome(PdfDocument pdf, PdfPage page, PdfFont bold, PdfFont regular,
        string badgeText, string sectionText, string pillText, DeviceRgb pillColor, int slideNum)
    {
        var c = new PdfCanvas(page);

        // Brand badge (x=48, y=474, w=56, h=28)
        DrawRoundedBox(pdf, page, 48, 474, 56, 28, 7, Blue, Blue, 0);
        using (var lc = new Canvas(c, new Rectangle(48, 474, 56, 28)))
        {
            lc.ShowTextAligned(new Paragraph(badgeText).SetFont(bold).SetFontSize(11.5f).SetFontColor(TextWhite),
                48 + 28, 474 + 14, TextAlignment.CENTER, VerticalAlignment.MIDDLE);
        }

        // Section label
        using (var lc = new Canvas(c, new Rectangle(114, 474, 420, 28)))
        {
            lc.ShowTextAligned(new Paragraph(sectionText).SetFont(bold).SetFontSize(13f).SetFontColor(SlateLight),
                114, 474 + 14, TextAlignment.LEFT, VerticalAlignment.MIDDLE);
        }

        // Top-right Pill
        DrawRoundedBox(pdf, page, 648, 474, 264, 28, 14, CardBg, pillColor, 1.0f);
        using (var lc = new Canvas(c, new Rectangle(648, 474, 264, 28)))
        {
            lc.ShowTextAligned(new Paragraph(pillText).SetFont(bold).SetFontSize(10.5f).SetFontColor(pillColor),
                648 + 132, 474 + 14, TextAlignment.CENTER, VerticalAlignment.MIDDLE);
        }

        // Footer divider line
        c.SaveState()
         .SetStrokeColor(CardBorder).SetLineWidth(0.75f)
         .MoveTo(48, 44).LineTo(W - 48, 44).Stroke()
         .RestoreState();

        // Footer left & right
        using (var lc = new Canvas(c, new Rectangle(48, 16, W - 96, 24)))
        {
            lc.ShowTextAligned(new Paragraph($"iText Core 9.8.2 Learning Studio (.NET 10)  •  {sectionText}")
                .SetFont(regular).SetFontSize(10f).SetFontColor(SlateMuted),
                48, 28, TextAlignment.LEFT, VerticalAlignment.MIDDLE);
            lc.ShowTextAligned(new Paragraph($"Slide {slideNum} / 7")
                .SetFont(bold).SetFontSize(10f).SetFontColor(SlateMuted),
                W - 48, 28, TextAlignment.RIGHT, VerticalAlignment.MIDDLE);
        }
    }

    private static void DrawSlideHeading(PdfDocument pdf, PdfPage page, PdfFont bold, PdfFont regular, string title, string subtitle)
    {
        DrawTextFromTop(pdf, page, bold, 25, TextWhite, title, 48, 456, 864, 40, 1.15f);
        DrawTextFromTop(pdf, page, regular, 13f, SlateMuted, subtitle, 48, 418, 864, 30, 1.3f);
    }

    private static void DrawPill(PdfDocument pdf, PdfPage page, PdfFont bold, float x, float y, float w, float h, string text, DeviceRgb border, DeviceRgb textColor)
    {
        DrawRoundedBox(pdf, page, x, y, w, h, h / 2f, CardBg, border, 0.9f);
        using var lc = new Canvas(new PdfCanvas(page), new Rectangle(x, y, w, h));
        lc.ShowTextAligned(new Paragraph(text).SetFont(bold).SetFontSize(10.5f).SetFontColor(textColor),
            x + w / 2f, y + h / 2f, TextAlignment.CENTER, VerticalAlignment.MIDDLE);
    }

    private static void DrawStatCard(PdfDocument pdf, PdfPage page, PdfFont bold, PdfFont regular,
        float x, float y, float w, float h, string number, string label, DeviceRgb accent)
    {
        DrawRoundedBox(pdf, page, x, y, w, h, 12, CardBg, accent, 1.1f);
        using var lc = new Canvas(new PdfCanvas(page), new Rectangle(x, y, w, h));
        lc.ShowTextAligned(new Paragraph(number).SetFont(bold).SetFontSize(34f).SetFontColor(accent),
            x + w / 2f, y + h * 0.62f, TextAlignment.CENTER, VerticalAlignment.MIDDLE);
        lc.ShowTextAligned(new Paragraph(label).SetFont(regular).SetFontSize(11.5f).SetFontColor(SlateLight),
            x + w / 2f, y + h * 0.25f, TextAlignment.CENTER, VerticalAlignment.MIDDLE);
    }

    private static void DrawAccentCard(PdfDocument pdf, PdfPage page, PdfFont bold, PdfFont regular,
        float x, float y, float w, float h, string title, string body, DeviceRgb accent, float titleSize, float bodySize)
    {
        var c = new PdfCanvas(page);
        // Clip card background + top accent bar inside rounded rectangle so corners stay smooth!
        c.SaveState()
         .RoundRectangle(x, y, w, h, 10).Clip().EndPath()
         .SetFillColor(CardBg).Rectangle(x, y, w, h).Fill()
         .SetFillColor(accent).Rectangle(x, y + h - 4f, w, 4f).Fill()
         .RestoreState();

        // Subtle outer border
        c.SaveState()
         .SetStrokeColor(CardBorder).SetLineWidth(0.75f)
         .RoundRectangle(x, y, w, h, 10).Stroke()
         .RestoreState();

        // Card text (generous inner bounds so multi-line Thai never clips)
        using var lc = new Canvas(c, new Rectangle(x + 12, y + 6, w - 24, h - 16));
        lc.Add(new Paragraph(title).SetFont(bold).SetFontSize(titleSize).SetFontColor(TextWhite).SetMarginTop(0).SetMarginBottom(4).SetMultipliedLeading(1.15f));
        lc.Add(new Paragraph(body).SetFont(regular).SetFontSize(bodySize).SetFontColor(SlateLight).SetMargin(0).SetMultipliedLeading(1.32f));
    }

    private void DrawBrowserScreenshot(PdfDocument pdf, PdfPage page, PdfFont regular, float x, float y, float w, float h)
    {
        var c = new PdfCanvas(page);
        float barH = 24f;

        // Clipped rounded browser window + top bar
        c.SaveState()
         .RoundRectangle(x, y, w, h, 10).Clip().EndPath()
         .SetFillColor(CardBg).Rectangle(x, y, w, h).Fill()
         .SetFillColor(new DeviceRgb(11, 17, 32)).Rectangle(x, y + h - barH, w, barH).Fill()
         .RestoreState();

        // Traffic light dots
        c.SaveState();
        c.SetFillColor(new DeviceRgb(239, 68, 68)).Circle(x + 16, y + h - barH / 2f, 4f).Fill();
        c.SetFillColor(new DeviceRgb(245, 158, 11)).Circle(x + 29, y + h - barH / 2f, 4f).Fill();
        c.SetFillColor(new DeviceRgb(34, 197, 94)).Circle(x + 42, y + h - barH / 2f, 4f).Fill();
        c.RestoreState();

        // URL label
        using (var lc = new Canvas(c, new Rectangle(x + 56, y + h - barH, w - 68, barH)))
        {
            lc.ShowTextAligned(new Paragraph("http://localhost:5088  —  iText Core 9.8.2 Learning Studio")
                .SetFont(regular).SetFontSize(9f).SetFontColor(SlateMuted),
                x + 56, y + h - barH / 2f, TextAlignment.LEFT, VerticalAlignment.MIDDLE);
        }

        // Screenshot image clipped cleanly inside the rounded frame
        if (File.Exists(_appPreviewPath))
        {
            var imgData = ImageDataFactory.Create(_appPreviewPath);
            c.SaveState()
             .RoundRectangle(x, y, w, h - barH, 8).Clip().EndPath();
            c.AddImageFittedIntoRectangle(imgData, new Rectangle(x + 2, y + 2, w - 4, h - barH - 2), false);
            c.RestoreState();
        }

        // Outer border
        c.SaveState()
         .SetStrokeColor(CardBorder).SetLineWidth(1.0f)
         .RoundRectangle(x, y, w, h, 10).Stroke()
         .RestoreState();
    }

    private static void DrawRoundedBox(PdfDocument pdf, PdfPage page, float x, float y, float w, float h, float r,
        Color fill, Color stroke, float lineWidth)
    {
        var c = new PdfCanvas(page);
        c.SaveState()
         .SetFillColor(fill)
         .RoundRectangle(x, y, w, h, r)
         .Fill();
        if (lineWidth > 0)
        {
            c.SetStrokeColor(stroke).SetLineWidth(lineWidth)
             .RoundRectangle(x, y, w, h, r)
             .Stroke();
        }
        c.RestoreState();
    }

    private static void DrawTextFromTop(PdfDocument pdf, PdfPage page, PdfFont font, float size, Color color,
        string text, float x, float topY, float w, float h, float leading)
    {
        using var lc = new Canvas(new PdfCanvas(page), new Rectangle(x, topY - h, w, h));
        lc.Add(new Paragraph(text).SetFont(font).SetFontSize(size).SetFontColor(color).SetMargin(0).SetMultipliedLeading(leading));
    }

    private static void DrawTextCentered(PdfDocument pdf, PdfPage page, PdfFont font, float size, Color color,
        string text, float x, float y, float w)
    {
        using var lc = new Canvas(new PdfCanvas(page), new Rectangle(x, y, w, 60));
        lc.ShowTextAligned(new Paragraph(text).SetFont(font).SetFontSize(size).SetFontColor(color),
            x + w / 2f, y + 18, TextAlignment.CENTER, VerticalAlignment.MIDDLE);
    }

    /// <summary>
    /// Draws a full-bleed dark slate background + subtle translucent ambient glow circles on every slide (zero white margins!).
    /// </summary>
    private sealed class SlideBackgroundHandler : AbstractPdfDocumentEventHandler
    {
        protected override void OnAcceptedEvent(AbstractPdfDocumentEvent currentEvent)
        {
            var docEvent = (PdfDocumentEvent)currentEvent;
            var page = docEvent.GetPage();
            var size = page.GetPageSize();
            float w = size.GetWidth(), h = size.GetHeight();

            var canvas = new PdfCanvas(page.NewContentStreamBefore(), page.GetResources(), docEvent.GetDocument());
            canvas.SaveState();

            // Full-bleed dark background (extended by 2pt on all sides to guarantee zero edge seams in any viewer)
            canvas.SetFillColor(BgDark).Rectangle(-2, -2, w + 4, h + 4).Fill();

            // Subtle ambient radial glows (concentric soft circles with low fill opacity)
            float[] radii = { 260, 200, 140, 85 };
            float[] alphas = { 0.03f, 0.04f, 0.05f, 0.05f };
            for (int i = 0; i < radii.Length; i++)
            {
                canvas.SetExtGState(new PdfExtGState().SetFillOpacity(alphas[i]));
                canvas.SetFillColor(Blue).Circle(w - 60, h - 30, radii[i]).Fill();
                canvas.SetFillColor(Purple).Circle(60, 30, radii[i]).Fill();
            }

            canvas.RestoreState();
        }
    }
}
