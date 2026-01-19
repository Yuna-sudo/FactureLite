using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;

namespace FactureLite.Models;

public class Invoice
{
    public string InvoiceNumber { get; set; }
    public DateTime Date { get; set; }
    public CompanyInfo Company { get; set; }
    public string ClientName { get; set; }
    public List<InvoiceItem> Items { get; set; } = new();
}
