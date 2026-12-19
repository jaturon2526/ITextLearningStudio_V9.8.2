using System.Reflection;
using System.Text;
using iText.Barcodes;
using iText.Bouncycastle.Crypto;
using iText.Commons.Actions;
using iText.Forms;
using iText.IO.Font;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Event;
using iText.Layout;
using iText.Pdfa;
using iText.Pdfua;
using iText.Signatures;
using iText.Svg.Converter;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;
using Org.BouncyCastle.Pkcs;

namespace ITextLearningStudio.Services;

public class PdfScriptGlobals
{
    public string FontRegularPath { get; init; } = string.Empty;
    public string FontBoldPath { get; init; } = string.Empty;
    public string FontItalicPath { get; init; } = string.Empty;
    public string FontBoldItalicPath { get; init; } = string.Empty;
    public string SampleLogoPath { get; init; } = string.Empty;
    public string SampleSignaturePath { get; init; } = string.Empty;
    public string SampleIccProfilePath { get; init; } = string.Empty;
    public string DemoP12Path { get; init; } = string.Empty;
    public string DemoP12Password { get; init; } = "123456";
    public byte[]? CustomP12Bytes { get; init; }
    public string? CustomP12Password { get; init; }

    public PdfFont CreateThaiFont() =>
        PdfFontFactory.CreateFont(FontRegularPath, PdfEncodings.IDENTITY_H, PdfFontFactory.EmbeddingStrategy.PREFER_EMBEDDED);

    public PdfFont CreateThaiBoldFont() =>
        PdfFontFactory.CreateFont(FontBoldPath, PdfEncodings.IDENTITY_H, PdfFontFactory.EmbeddingStrategy.PREFER_EMBEDDED);

    public PdfFont CreateThaiItalicFont() =>
        PdfFontFactory.CreateFont(FontItalicPath, PdfEncodings.IDENTITY_H, PdfFontFactory.EmbeddingStrategy.PREFER_EMBEDDED);

    public PdfFont CreateThaiBoldItalicFont() =>
        PdfFontFactory.CreateFont(FontBoldItalicPath, PdfEncodings.IDENTITY_H, PdfFontFactory.EmbeddingStrategy.PREFER_EMBEDDED);

    public byte[] GetActiveP12Bytes() =>
        CustomP12Bytes is { Length: > 0 } ? CustomP12Bytes : File.ReadAllBytes(DemoP12Path);

    public string GetActiveP12Password() =>
        CustomP12Bytes is { Length: > 0 } ? (CustomP12Password ?? string.Empty) : DemoP12Password;
}

public class RoslynRunnerService
{
    private readonly FontService _fonts;
    private readonly CertGeneratorService _certs;
    private readonly string _sampleLogoPath;
    private readonly string _sampleSignaturePath;
    private readonly string _sampleIccProfilePath;
    private readonly ScriptOptions _scriptOptions;

    public RoslynRunnerService(FontService fonts, CertGeneratorService certs, IWebHostEnvironment env)
    {
        _fonts = fonts;
        _certs = certs;
        _sampleLogoPath = System.IO.Path.Combine(env.ContentRootPath, "Assets", "Images", "logo.png");
        _sampleSignaturePath = System.IO.Path.Combine(env.ContentRootPath, "Assets", "Images", "signature.png");
        _sampleIccProfilePath = System.IO.Path.Combine(env.ContentRootPath, "Assets", "Color", "sRGB.icc");

        var assemblies = new HashSet<Assembly>
        {
            typeof(object).Assembly,
            typeof(Enumerable).Assembly,
            typeof(MemoryStream).Assembly,
            typeof(Encoding).Assembly,
            typeof(PdfDocument).Assembly,       // itext.kernel
            typeof(Document).Assembly,          // itext.layout
            typeof(PdfEncodings).Assembly,      // itext.io
            typeof(PdfSigner).Assembly,         // itext.sign
            typeof(BarcodeQRCode).Assembly,     // itext.barcodes
            typeof(PdfAcroForm).Assembly,       // itext.forms
            typeof(SvgConverter).Assembly,      // itext.svg
            typeof(PdfADocument).Assembly,      // itext.pdfa
            typeof(PdfUADocument).Assembly,     // itext.pdfua
            typeof(IEventHandler).Assembly,     // itext.commons
            typeof(PrivateKeyBC).Assembly,      // itext.bouncy-castle-adapter
            typeof(Pkcs12Store).Assembly,       // BouncyCastle.Cryptography
            typeof(PdfScriptGlobals).Assembly
        };

        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            if (!asm.IsDynamic && !string.IsNullOrWhiteSpace(asm.Location))
            {
                var name = asm.GetName().Name ?? string.Empty;
                if (name.StartsWith("itext", StringComparison.OrdinalIgnoreCase) ||
                    name.StartsWith("BouncyCastle", StringComparison.OrdinalIgnoreCase) ||
                    name.StartsWith("System.Runtime", StringComparison.OrdinalIgnoreCase))
                {
                    assemblies.Add(asm);
                }
            }
        }

        _scriptOptions = ScriptOptions.Default
            .WithReferences(assemblies)
            .WithImports(
                "System",
                "System.IO",
                "System.Linq",
                "System.Text",
                "System.Collections.Generic",
                "iText.Barcodes",
                "iText.Barcodes.Qrcode",
                "iText.Bouncycastle.Crypto",
                "iText.Bouncycastle.X509",
                "iText.Commons.Actions",
                "iText.Commons.Bouncycastle.Cert",
                "iText.Commons.Bouncycastle.Crypto",
                "iText.Forms",
                "iText.Forms.Fields",
                "iText.Forms.Form.Element",
                "iText.IO.Font",
                "iText.IO.Font.Constants",
                "iText.IO.Image",
                "iText.Kernel.Colors",
                "iText.Kernel.Colors.Gradients",
                "iText.Kernel.Contrast",
                "iText.Kernel.Crypto",
                "iText.Kernel.Font",
                "iText.Kernel.Geom",
                "iText.Kernel.Mac",
                "iText.Kernel.Pdf",
                "iText.Kernel.Pdf.Action",
                "iText.Kernel.Pdf.Annot",
                "iText.Kernel.Pdf.Canvas",
                "iText.Kernel.Pdf.Canvas.Draw",
                "iText.Kernel.Pdf.Canvas.Parser",
                "iText.Kernel.Pdf.Canvas.Parser.Listener",
                "iText.Kernel.Pdf.Event",
                "iText.Kernel.Pdf.Extgstate",
                "iText.Kernel.Pdf.Filespec",
                "iText.Kernel.Pdf.Layer",
                "iText.Kernel.Pdf.Navigation",
                "iText.Kernel.Pdf.Tagging",
                "iText.Kernel.Pdf.Xobject",
                "iText.Kernel.Utils",
                "iText.Layout",
                "iText.Layout.Borders",
                "iText.Layout.Element",
                "iText.Layout.Properties",
                "iText.Layout.Properties.Margins",
                "iText.Layout.Renderer",
                "iText.Pdfa",
                "iText.Pdfua",
                "iText.Signatures",
                "iText.Signatures.Validation",
                "iText.Signatures.Validation.Report",
                "iText.Svg.Converter",
                "Org.BouncyCastle.Asn1.X509",
                "Org.BouncyCastle.Crypto",
                "Org.BouncyCastle.Crypto.Generators",
                "Org.BouncyCastle.Crypto.Operators",
                "Org.BouncyCastle.Crypto.Parameters",
                "Org.BouncyCastle.Math",
                "Org.BouncyCastle.Pkcs",
                "Org.BouncyCastle.Security",
                "Org.BouncyCastle.X509"
            );
    }

    public async Task<(byte[]? PdfBytes, string? Error, List<string> Diagnostics)> ExecuteAsync(
        string code,
        byte[]? customP12Bytes = null,
        string? customP12Password = null,
        CancellationToken ct = default)
    {
        var globals = new PdfScriptGlobals
        {
            FontRegularPath = _fonts.RegularPath,
            FontBoldPath = _fonts.BoldPath,
            FontItalicPath = _fonts.ItalicPath,
            FontBoldItalicPath = _fonts.BoldItalicPath,
            SampleLogoPath = _sampleLogoPath,
            SampleSignaturePath = _sampleSignaturePath,
            SampleIccProfilePath = _sampleIccProfilePath,
            DemoP12Path = _certs.DemoP12Path,
            DemoP12Password = _certs.DemoP12Password,
            CustomP12Bytes = customP12Bytes,
            CustomP12Password = customP12Password
        };

        try
        {
            var result = await CSharpScript.EvaluateAsync<object>(code, _scriptOptions, globals, cancellationToken: ct);
            if (result is byte[] bytes && bytes.Length > 0)
            {
                return (bytes, null, new List<string>());
            }

            return (null, "โค้ดต้องคืนค่าเป็น byte[] ของไฟล์ PDF (เช่น return ms.ToArray();)", new List<string>());
        }
        catch (CompilationErrorException ex)
        {
            var diags = ex.Diagnostics.Select(d => d.ToString()).ToList();
            return (null, "พบข้อผิดพลาดตอน Compile โค้ด C#", diags);
        }
        catch (Exception ex)
        {
            return (null, $"เกิดข้อผิดพลาดขณะรันโค้ด: {ex.Message}", new List<string> { ex.ToString() });
        }
    }
}
