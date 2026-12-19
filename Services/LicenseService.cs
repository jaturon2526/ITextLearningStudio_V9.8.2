using iText.Licensing.Base;
using iText.Licensing.Base.Reporting;

namespace ITextLearningStudio.Services;

public class LicenseService
{
    public string LicenseDirectory { get; }
    public string LocalReportsDirectory { get; }
    public bool IsLicenseLoaded { get; private set; }
    public string? LoadedFileName { get; private set; }
    public string StatusMessage { get; private set; } = "ยังไม่ได้วางไฟล์ License (รันด้วย iText Core 9.8.2 ปกติ)";

    public LicenseService(IWebHostEnvironment env, ILogger<LicenseService> logger)
    {
        LicenseDirectory = System.IO.Path.Combine(env.ContentRootPath, "Assets", "License");
        LocalReportsDirectory = System.IO.Path.Combine(LicenseDirectory, "reports");
        Directory.CreateDirectory(LicenseDirectory);
        Directory.CreateDirectory(LocalReportsDirectory);

        Initialize(logger);
    }

    private void Initialize(ILogger<LicenseService> logger)
    {
        // ตั้งค่า Local Reporting เสมอ เพื่อเก็บรายงานการใช้งานไว้ในเครื่อง (Offline)
        LicenseKeyReportingConfigurer.UseLocalReporting(LocalReportsDirectory);

        var licenseFile = Directory.GetFiles(LicenseDirectory, "*.json").FirstOrDefault();
        if (licenseFile == null)
        {
            logger.LogInformation(
                "No iText license (.json) found in {Dir}. Drop your license key there to enable pdfCalligraph Thai shaping.",
                LicenseDirectory);
            return;
        }

        try
        {
            LicenseKey.LoadLicenseFile(new FileInfo(licenseFile));
            IsLicenseLoaded = true;
            LoadedFileName = System.IO.Path.GetFileName(licenseFile);
            StatusMessage = $"โหลด License สำเร็จ ({LoadedFileName}) • pdfCalligraph 5.1.1 พร้อมใช้งาน (Local Reporting Offline)";
            logger.LogInformation("Loaded iText license from {File} with Local Reporting at {ReportsDir}",
                licenseFile, LocalReportsDirectory);
        }
        catch (Exception ex)
        {
            IsLicenseLoaded = false;
            StatusMessage = $"โหลด License ไม่สำเร็จ ({System.IO.Path.GetFileName(licenseFile)}): {ex.Message}";
            logger.LogError(ex, "Failed to load iText license file {File}", licenseFile);
        }
    }
}
