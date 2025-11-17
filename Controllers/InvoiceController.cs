using InvoiceSystem.DTOs.Invoice;
using InvoiceSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceSystem.Controllers
{
    [ApiController]
    [Route("api/invoice")]
    public class InvoiceController : ControllerBase
    {
        private readonly IInvoiceService _svc;
        public InvoiceController(IInvoiceService svc) => _svc = svc;

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddInvoiceDto dto)
        {
            if (dto == null || dto.Items == null || dto.Items.Count == 0) return BadRequest("Invalid invoice payload");

            // basic validation
            if (string.IsNullOrWhiteSpace(dto.InvoiceNumber)) dto.InvoiceNumber = $"INV-{DateTime.UtcNow.Ticks}";

            var id = await _svc.AddInvoiceAsync(dto);
            return Ok(new { message = "Invoice added", invoiceId = id });
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Edit([FromBody] EditInvoiceDto dto)
        {
            if (dto == null || dto.InvoiceId <= 0) return BadRequest("Invalid payload");
            var ok = await _svc.EditInvoiceAsync(dto);
            return ok ? Ok(new { message = "Invoice updated" }) : StatusCode(500, "Could not update invoice");
        }

        [HttpPatch("void/{id:int}")]
        public async Task<IActionResult> Void([FromRoute] int id)
        {
            var ok = await _svc.VoidInvoiceAsync(id);
            return ok ? Ok(new { message = "Invoice voided" }) : NotFound(new { message = "Invoice not found" });
        }

        [HttpPost("search")]
        public async Task<IActionResult> Search([FromBody] SearchInvoiceDto dto)
        {
            var results = await _svc.SearchInvoiceAsync(dto);
            return Ok(results);
        }
    }
}
