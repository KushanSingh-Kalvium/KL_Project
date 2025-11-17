namespace InvoiceSystem.DTOs.Invoice
{
    public class InvoiceItemDto
    {
        public string Description { get; set; }
        public int Quantity { get; set; }
        public decimal Rate { get; set; }
        public decimal DiscountPercent { get; set; } // e.g., 10 for 10%
        public decimal DiscountAmount { get; set; } // absolute discount (optional)
    }
}
