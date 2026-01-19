using FactureLite.Models;
using FactureLite.Services;

namespace FactureLite
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            var lastInvoice = StorageService.LoadInvoice();
            if (lastInvoice != null)
            {
                txtCompanyName.Text = lastInvoice.Company.Name;
                txtCompanyAddress.Text = lastInvoice.Company.Address;
                txtSiret.Text = lastInvoice.Company.Siret;

                gridItems.Rows.Clear();
            }
        }

        private void btnGeneratePdf_Click(object sender, EventArgs e)
        {
            var invoice = BuildInvoice();
            StorageService.SaveInvoice(invoice);
            PdfGenerator.Generate(invoice);
        }

        private Invoice BuildInvoice()
        {
            var invoice = new Invoice
            {
                InvoiceNumber = DateTime.Now.Ticks.ToString(),
                Date = DateTime.Now,
                ClientName = txtClientName.Text,
                Company = new CompanyInfo
                {
                    Name = txtCompanyName.Text,
                    Address = txtCompanyAddress.Text,
                    Siret = txtSiret.Text
                }
            };

            foreach (DataGridViewRow row in gridItems.Rows)
            {
                if (row.IsNewRow)
                    continue;

                var nameCell = row.Cells[0].Value;
                var quantityCell = row.Cells[1].Value;
                var priceCell = row.Cells[2].Value;

                if (nameCell == null)
                    continue;

                int quantity = 0;
                decimal price = 0;

                int.TryParse(quantityCell?.ToString(), out quantity);
                decimal.TryParse(priceCell?.ToString(), out price);

                invoice.Items.Add(new InvoiceItem
                {
                    Name = nameCell.ToString(),
                    Quantity = quantity,
                    UnitPrice = price
                });
            }

            return invoice;
        }
    }
}
