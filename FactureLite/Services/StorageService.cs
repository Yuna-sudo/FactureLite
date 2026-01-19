using FactureLite.Models;
using System.IO;
using System.Text.Json;

namespace FactureLite.Services;

public static class StorageService
{
    private static string path = "last_invoice.json";

    public static void SaveInvoice(Invoice invoice)
    {
        var json = JsonSerializer.Serialize(invoice, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(path, json);
    }

    public static Invoice LoadInvoice()
    {
        if (!File.Exists(path))
            return null;

        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<Invoice>(json);
    }
}
