using InvoiceSystem.DTOs.Invoice;
using InvoiceSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InvoiceSystem.Services.Interfaces
{
    public interface IInvoiceService
    {
        Task<int> AddInvoiceAsync(AddInvoiceDto dto);
        Task<bool> EditInvoiceAsync(EditInvoiceDto dto);
        Task<bool> VoidInvoiceAsync(int invoiceId);
        Task<IEnumerable<Invoice>> SearchInvoiceAsync(SearchInvoiceDto dto);
    }
}
