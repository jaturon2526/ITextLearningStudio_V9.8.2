namespace ITextLearningStudio.Services;

public class LicenseService
{
    public string LicenseDirectory { get; }
    public string LocalReportsDirectory { get; }
    public bool IsLicenseLoaded => false;
    public string? LoadedFileName => null;
    public string StatusMessage { get; } = "ใช้งาน iText Core 9.8.2 (Open Source / AGPL Free Version — ไม่ใช้ pdfCalligraph)";

    public LicenseService(IWebHostEnvironment env, ILogger<LicenseService> logger)
    {
        LicenseDirectory = System.IO.Path.Combine(env.ContentRootPath, "Assets", "License");
        LocalReportsDirectory = System.IO.Path.Combine(LicenseDirectory, "reports");
        logger.LogInformation("Running iText Core 9.8.2 in Open Source (AGPL) free mode without commercial pdfCalligraph.");
    }
}
