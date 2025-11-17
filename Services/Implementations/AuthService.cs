using InvoiceSystem.Services.Interfaces;

namespace InvoiceSystem.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _config;
        public AuthService(IConfiguration config) => _config = config;

        public bool ValidateApiKey(string key)
        {
            var real = _config.GetValue<string>("AppSettings:ApiKey");
            return !string.IsNullOrEmpty(real) && real == key;
        }
    }
}
