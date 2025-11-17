using System.Threading.Tasks;

namespace InvoiceSystem.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendInvoiceEmailAsync(string toEmail, string subject, string htmlBody);
    }
}
