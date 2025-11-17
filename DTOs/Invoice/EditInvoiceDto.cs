using System.Collections.Generic;

namespace InvoiceSystem.DTOs.Invoice
{
    public class EditInvoiceDto
    {
        public int InvoiceId { get; set; }
        public List<InvoiceItemDto> Items { get; set; } = new();
        public string Status { get; set; }
    }
}
