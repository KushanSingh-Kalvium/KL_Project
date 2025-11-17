namespace InvoiceSystem.Services.Interfaces
{
    public interface IAuthService
    {
        bool ValidateApiKey(string key);
    }
}
