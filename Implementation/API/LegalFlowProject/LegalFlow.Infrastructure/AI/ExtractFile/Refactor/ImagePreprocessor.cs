using ImageMagick;

namespace LegalFlow.Infrastructure.AI.ExtractFile.Ocr;

/// <summary>
/// Single shared preprocessing pipeline used both for raw uploaded images
/// and for PDF pages rendered to images before OCR.
/// </summary>
internal static class ImagePreprocessor
{
    private const uint TargetMinWidth = 2000;

    public static byte[] Enhance(byte[] imageBytes)
    {
        using var image = new MagickImage(imageBytes);

        if (image.Width < TargetMinWidth)
        {
            var factor = TargetMinWidth / (double)image.Width;
            image.Resize((uint)(image.Width * factor), (uint)(image.Height * factor));
        }

        image.ColorType = ColorType.Grayscale;
        image.Despeckle();
        image.ContrastStretch(new Percentage(2), new Percentage(2));
        image.AutoThreshold(AutoThresholdMethod.OTSU);
        image.Deskew(new Percentage(40));

        return image.ToByteArray(MagickFormat.Png);
    }
}
