using System;

namespace InvoiceSystem.DTOs.Invoice
{
    public class SearchInvoiceDto
    {
        public int? CustomerId { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
