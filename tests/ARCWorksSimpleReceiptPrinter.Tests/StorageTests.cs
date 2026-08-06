using System.Text.Json;
using Xunit;

namespace FMPReceiptPrinter.Tests;

public sealed class StorageTests
{
    [Fact]
    public void LoadTemplatesFrom_SkipsMalformedFileAndKeepsValidTemplate()
    {
        var folder = Path.Combine(Path.GetTempPath(), $"arcworks-template-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(folder);
        try
        {
            File.WriteAllText(Path.Combine(folder, "broken.json"), "{ definitely not valid json");
            File.WriteAllText(
                Path.Combine(folder, "valid.json"),
                JsonSerializer.Serialize(new ReceiptTemplate { Name = "Valid", BusinessName = "Test Business" }));

            var templates = Storage.LoadTemplatesFrom(folder);

            var template = Assert.Single(templates);
            Assert.Equal("Valid", template.Name);
            Assert.Equal("Test Business", template.BusinessName);
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }

    [Fact]
    public void ReceiptTemplate_DefaultsDoNotContainBusinessIdentity()
    {
        var template = new ReceiptTemplate();

        Assert.Equal("", template.BusinessName);
        Assert.Equal("", template.Proprietor);
        Assert.Equal("", template.Address);
        Assert.Equal("", template.Contact);
        Assert.Equal("", template.LogoFile);
    }
}
