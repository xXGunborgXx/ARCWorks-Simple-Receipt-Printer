using Xunit;

namespace FMPReceiptPrinter.Tests;

public sealed class ReceiptRendererTests
{
    [Fact]
    public void DrawPage_ReleasesLogoFileAfterRendering()
    {
        var assets = Path.Combine(AppContext.BaseDirectory, "Assets");
        Directory.CreateDirectory(assets);
        var logoName = $"resource-test-{Guid.NewGuid():N}.png";
        var logoPath = Path.Combine(assets, logoName);

        using (var source = new Bitmap(16, 16))
        {
            using var graphics = Graphics.FromImage(source);
            graphics.Clear(Color.DarkBlue);
            source.Save(logoPath);
        }

        using (var page = new Bitmap(850, 1098))
        using (var graphics = Graphics.FromImage(page))
        {
            ReceiptRenderer.DrawPage(
                graphics,
                new RectangleF(0, 0, 850, 1098),
                new ReceiptData(),
                new ReceiptTemplate { LogoFile = logoName },
                new HashSet<ReceiptSlot> { ReceiptSlot.TopLeft });
        }

        File.Delete(logoPath);
        Assert.False(File.Exists(logoPath));
    }
}
