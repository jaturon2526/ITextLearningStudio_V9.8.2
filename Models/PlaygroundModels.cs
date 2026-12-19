namespace ITextLearningStudio.Models;

public class RichTextRun
{
    public string Text { get; set; } = string.Empty;
    public bool Bold { get; set; }
    public bool Italic { get; set; }
    public bool Underline { get; set; }
    public string? Color { get; set; }
    public string? Background { get; set; }
    public float? FontSize { get; set; }
}

public class RichTextBlock
{
    public string Type { get; set; } = "paragraph"; // paragraph, heading, div, table, list
    public string Align { get; set; } = "left"; // left, center, right, justify
    public int? HeadingLevel { get; set; }
    public List<RichTextRun> Runs { get; set; } = new();
    public List<List<string>>? TableRows { get; set; }
    public string? BackgroundColor { get; set; }
    public string? BorderColor { get; set; }
}

public class PdfOptions
{
    public string? HeaderText { get; set; }
    public string? FooterText { get; set; }
    public bool ShowPageNumbers { get; set; } = true;
    public string? WatermarkText { get; set; }
    public bool EnableEncrypt { get; set; }
    public string? UserPassword { get; set; }
    public string? OwnerPassword { get; set; }
    public bool EnableSign { get; set; }
    public string? SignerName { get; set; }
    public string? SignReason { get; set; }
    public string? SignLocation { get; set; }
    public string? CustomP12Base64 { get; set; }
    public string? CustomP12Password { get; set; }
}

public class RichTextPdfRequest
{
    public List<RichTextBlock> Blocks { get; set; } = new();
    public PdfOptions Options { get; set; } = new();
}

public class RichTextCodePreviewResponse
{
    public string CSharpCode { get; set; } = string.Empty;
}

public class CodeRunRequest
{
    public string Code { get; set; } = string.Empty;
    public string? CustomP12Base64 { get; set; }
    public string? CustomP12Password { get; set; }
}

public class CodeRunErrorResponse
{
    public string Message { get; set; } = string.Empty;
    public List<string> Diagnostics { get; set; } = new();
}

public class DecryptRequest
{
    public string PdfBase64 { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
