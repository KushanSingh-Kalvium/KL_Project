using InvoiceSystem.Data;
using InvoiceSystem.Middleware;
using InvoiceSystem.Services.Implementations;
using InvoiceSystem.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Config & DI
builder.Services.AddSingleton<DapperContext>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// Allow CORS for local testing (optional)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseRouting();

// API Key Middleware
app.UseMiddleware<ApiKeyAuth>();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

app.Run();
