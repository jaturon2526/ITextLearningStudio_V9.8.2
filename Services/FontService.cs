using iText.IO.Font;
using iText.Kernel.Font;

namespace ITextLearningStudio.Services;

public class FontService
{
    public string RegularPath { get; }
    public string BoldPath { get; }
    public string ItalicPath { get; }
    public string BoldItalicPath { get; }

    public FontService(IWebHostEnvironment env)
    {
        var fontsDir = Path.Combine(env.ContentRootPath, "Assets", "Fonts");
        RegularPath = Path.Combine(fontsDir, "Sarabun-Regular.ttf");
        BoldPath = Path.Combine(fontsDir, "Sarabun-Bold.ttf");
        ItalicPath = Path.Combine(fontsDir, "Sarabun-Italic.ttf");
        BoldItalicPath = Path.Combine(fontsDir, "Sarabun-BoldItalic.ttf");
    }

    public PdfFont CreateRegular() =>
        PdfFontFactory.CreateFont(RegularPath, PdfEncodings.IDENTITY_H, PdfFontFactory.EmbeddingStrategy.PREFER_EMBEDDED);

    public PdfFont CreateBold() =>
        PdfFontFactory.CreateFont(BoldPath, PdfEncodings.IDENTITY_H, PdfFontFactory.EmbeddingStrategy.PREFER_EMBEDDED);

    public PdfFont CreateItalic() =>
        PdfFontFactory.CreateFont(ItalicPath, PdfEncodings.IDENTITY_H, PdfFontFactory.EmbeddingStrategy.PREFER_EMBEDDED);

    public PdfFont CreateBoldItalic() =>
        PdfFontFactory.CreateFont(BoldItalicPath, PdfEncodings.IDENTITY_H, PdfFontFactory.EmbeddingStrategy.PREFER_EMBEDDED);

    public PdfFont CreateStyled(bool bold, bool italic) => (bold, italic) switch
    {
        (true, true) => CreateBoldItalic(),
        (true, false) => CreateBold(),
        (false, true) => CreateItalic(),
        _ => CreateRegular()
    };
}
