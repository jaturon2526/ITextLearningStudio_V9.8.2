using System.Text;
using iText.Kernel.Pdf;
using ITextLearningStudio.Models;
using ITextLearningStudio.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<LicenseService>();
builder.Services.AddSingleton<FontService>();
builder.Services.AddSingleton<CertGeneratorService>();
builder.Services.AddSingleton<RichTextPdfService>();
builder.Services.AddSingleton<RoslynRunnerService>();
builder.Services.AddSingleton<CurriculumRepository>();
builder.Services.AddSingleton<PresentationPdfService>();

var app = builder.Build();

// Initialize iText License (pdfCalligraph) + Local Reporting (Offline) before any PDF generation
app.Services.GetRequiredService<LicenseService>();

// Optional CLI mode: dotnet run -- --generate-presentation
if (args.Contains("--generate-presentation"))
{
    var outDir = System.IO.Path.Combine(app.Environment.ContentRootPath, "Presentation");
    Directory.CreateDirectory(outDir);
    var outPath = System.IO.Path.Combine(outDir, "ITextLearningStudio_V9.8.2_Presentation.pdf");
    var bytes = app.Services.GetRequiredService<PresentationPdfService>().GeneratePresentationPdf();
    File.WriteAllBytes(outPath, bytes);
    Console.WriteLine($"Generated iText 9.8.2 + pdfCalligraph presentation PDF: {outPath} ({bytes.Length:N0} bytes)");
    return;
}

// Initialize demo.p12 on startup
app.Services.GetRequiredService<CertGeneratorService>().EnsureDemoCertificate();

app.UseDefaultFiles();
app.UseStaticFiles();

// 1. Get all lessons, quizzes, and solutions
app.MapGet("/api/curriculum", (CurriculumRepository repo) => Results.Ok(repo.GetCurriculum()));

// 2. Demo .p12 certificate info & License info
app.MapGet("/api/license/info", (LicenseService license) => Results.Ok(new
{
    loaded = license.IsLicenseLoaded,
    fileName = license.LoadedFileName,
    licenseDirectory = license.LicenseDirectory,
    localReportsDirectory = license.LocalReportsDirectory,
    status = license.StatusMessage
}));

app.MapGet("/api/cert/info", (CertGeneratorService certs) => Results.Ok(new
{
    fileName = "demo.p12",
    password = certs.DemoP12Password,
    subject = "CN=iText Learning Studio Demo Signer, O=ITextLearningStudio, C=TH",
    ready = File.Exists(certs.DemoP12Path)
}));

// 3. Generate PDF from Rich Text Editor
app.MapPost("/api/pdf/richtext", (RichTextPdfRequest request, RichTextPdfService pdfService) =>
{
    try
    {
        var bytes = pdfService.GeneratePdf(request);
        return Results.File(bytes, "application/pdf", "itext-richtext-output.pdf");
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new CodeRunErrorResponse
        {
            Message = $"ไม่สามารถสร้างไฟล์ PDF ได้: {ex.Message}",
            Diagnostics = new List<string> { ex.ToString() }
        });
    }
});

// 4. Generate equivalent C# iText 9.8.2 code from Rich Text Editor
app.MapPost("/api/pdf/richtext/code", (RichTextPdfRequest request, RichTextPdfService pdfService) =>
{
    var code = pdfService.GenerateEquivalentCSharpCode(request);
    return Results.Ok(new RichTextCodePreviewResponse { CSharpCode = code });
});

// 5. Compile & Run C# iText 9.8.2 code via Roslyn Sandbox
app.MapPost("/api/pdf/run-code", async (CodeRunRequest request, RoslynRunnerService runner, CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(request.Code))
    {
        return Results.BadRequest(new CodeRunErrorResponse { Message = "กรุณากรอกโค้ด C# ก่อนกดรัน" });
    }

    byte[]? p12Bytes = null;
    if (!string.IsNullOrWhiteSpace(request.CustomP12Base64))
    {
        try
        {
            p12Bytes = Convert.FromBase64String(request.CustomP12Base64);
        }
        catch
        {
            return Results.BadRequest(new CodeRunErrorResponse { Message = "ไฟล์ .p12 ที่อัปโหลดไม่ถูกต้อง" });
        }
    }

    var (pdfBytes, error, diagnostics) = await runner.ExecuteAsync(
        request.Code,
        p12Bytes,
        request.CustomP12Password,
        ct);

    if (error != null || pdfBytes == null)
    {
        return Results.BadRequest(new CodeRunErrorResponse
        {
            Message = error ?? "เกิดข้อผิดพลาดไม่ทราบสาเหตุ",
            Diagnostics = diagnostics
        });
    }

    return Results.File(pdfBytes, "application/pdf", "itext-code-output.pdf");
});

// 6. Decrypt an uploaded password-protected PDF
app.MapPost("/api/pdf/decrypt", (DecryptRequest request) =>
{
    try
    {
        var inputBytes = Convert.FromBase64String(request.PdfBase64);
        var readerProps = new ReaderProperties()
            .SetPassword(Encoding.UTF8.GetBytes(request.Password ?? string.Empty));

        using var outMs = new MemoryStream();
        using (var reader = new PdfReader(new MemoryStream(inputBytes), readerProps))
        using (var writer = new PdfWriter(outMs))
        using (var pdf = new PdfDocument(reader, writer))
        {
            // Opening with password and saving to an unencrypted PdfWriter decrypts the document
        }

        return Results.File(outMs.ToArray(), "application/pdf", "itext-decrypted.pdf");
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new CodeRunErrorResponse
        {
            Message = $"ถอดรหัสไม่สำเร็จ (ตรวจสอบรหัสผ่านอีกครั้ง): {ex.Message}"
        });
    }
});

// 7. Generate 16:9 Presentation PDF natively with iText Core 9.8.2
app.MapGet("/api/pdf/presentation", (PresentationPdfService pres) =>
    Results.File(pres.GeneratePresentationPdf(), "application/pdf", "ITextLearningStudio_V9.8.2_Presentation.pdf"));

app.Run();
