namespace FMPReceiptPrinter;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        Storage.Initialize();
        if (args.Contains("--render-preview", StringComparer.OrdinalIgnoreCase))
        {
            var template = Storage.LoadTemplates().FirstOrDefault() ?? new ReceiptTemplate();
            var receipt = new ReceiptData
            {
                ReceiptNumber = 123, Date = DateTime.Today, Customer = "Sample Restaurant", Address = "Naga City", Terms = "7 Days", DueDate = DateTime.Today.AddDays(7), DeliveryFee = 100,
                PreparedBy = "Frederick", Items = [new() { Quantity=12.5m, Description="Salmon Belly", UnitPrice=460m }, new() { Quantity=5m, Description="Cream Dory", UnitPrice=180m }]
            };
            var signature = Directory.GetFiles(Storage.SignatureFolder).FirstOrDefault();
            if (signature is not null) { receipt.SignatureFile = signature; receipt.UseESignature = true; }
            using var bitmap = new Bitmap(1275, 1647);
            using var graphics = Graphics.FromImage(bitmap);
            ReceiptRenderer.DrawPage(graphics, new RectangleF(0,0,bitmap.Width,bitmap.Height), receipt, template, Enum.GetValues<ReceiptSlot>().ToHashSet());
            var path = Path.Combine(AppContext.BaseDirectory, "receipt-preview.png"); bitmap.Save(path); Console.WriteLine(path); return;
        }
        using var singleInstance = new Mutex(true, @"Local\ARCWorksSimpleReceiptPrinter", out var isFirstInstance);
        if (!isFirstInstance)
        {
            MessageBox.Show("ARCWorks Simple Receipt Printer is already running.", "ARCWorks Simple Receipt Printer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        Application.Run(new MainForm());
    }
}
