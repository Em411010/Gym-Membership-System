using QRCoder;
using System.Drawing;
using System.Drawing.Imaging;

namespace GymMembership.Services;

public class QrCodeService
{
    public byte[] GenerateQrCodeBytes(string content)
    {
        using var qrGenerator = new QRCodeGenerator();
        var qrData = qrGenerator.CreateQrCode(content, QRCodeGenerator.ECCLevel.M);
        using var qrCode = new PngByteQRCode(qrData);
        return qrCode.GetGraphic(10);
    }

    public string SaveQrCodeImage(string memberCode, string? outputFolder = null)
    {
        outputFolder ??= Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GymMembership", "QRCodes");
        Directory.CreateDirectory(outputFolder);

        var bytes = GenerateQrCodeBytes(memberCode);
        var filePath = Path.Combine(outputFolder, $"{memberCode}.png");
        File.WriteAllBytes(filePath, bytes);
        return filePath;
    }

    public byte[] GenerateIdCard(string memberCode, string memberName, string planName, byte[]? photoBytes = null)
    {
        // Generate QR code bytes for embedding
        return GenerateQrCodeBytes(memberCode);
    }
}
