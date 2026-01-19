using FactureLite.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace FactureLite.Services;

public static class PdfGenerator
{
    public static void Generate(Invoice invoice)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var fileName = $"Facture_{invoice.InvoiceNumber}.pdf";

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);

                page.Content().Column(col =>
                {
                    col.Spacing(10);

                    col.Item().Text($"FACTURE {invoice.InvoiceNumber}")
                        .FontSize(20).Bold();

                    col.Item().Text($"Date : {invoice.Date:dd-MM-yyyy}");
                    col.Item().Text($"Client : {invoice.ClientName}");
                    col.Item().Text($"Entreprise : {invoice.Company.Name}");
                    col.Item().Text($"Adresse : {invoice.Company.Address}");
                    col.Item().Text($"SIRET : {invoice.Company.Siret}");
                    col.Item().LineHorizontal(1);

                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn();
                            c.ConstantColumn(60);
                            c.ConstantColumn(80);
                            c.ConstantColumn(80);
                        });

                        table.Header(h =>
                        {
                            h.Cell().Text("Produit").Bold();
                            h.Cell().Text("Qté").Bold();
                            h.Cell().Text("Prix").Bold();
                            h.Cell().Text("Total").Bold();
                        });

                        foreach (var item in invoice.Items)
                        {
                            table.Cell().Text(item.Name);
                            table.Cell().Text(item.Quantity.ToString());
                            table.Cell().Text(item.UnitPrice.ToString("0.00"));
                            table.Cell().Text(item.Total.ToString("0.00"));
                        }
                    });

                    decimal totalHT = invoice.Items.Sum(i => i.Total);
                    decimal tva = totalHT * 0.20m;
                    decimal totalTTC = totalHT + tva;

                    col.Item().AlignRight().Text($"TOTAL HT : {totalHT:0.00} €");
                    col.Item().AlignRight().Text($"TVA (20%) : {tva:0.00} €");
                    col.Item().AlignRight().Text($"TOTAL TTC : {totalTTC:0.00} €")
                        .FontSize(14).Bold();
                });
            });
        })
        .GeneratePdf(fileName);

        System.Diagnostics.Process.Start(
            new System.Diagnostics.ProcessStartInfo
            {
                FileName = fileName,
                UseShellExecute = true
            });
    }
}
