using System.Collections.Generic;

namespace InvoiceSystem.DTOs.Invoice
{
    public class AddInvoiceDto
    {
        public int CustomerId { get; set; }
        public string InvoiceNumber { get; set; }
        public List<InvoiceItemDto> Items { get; set; } = new();
    }
}
