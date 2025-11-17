using Dapper;
using InvoiceSystem.Data;
using InvoiceSystem.DTOs.Invoice;
using InvoiceSystem.Models;
using InvoiceSystem.Services.Interfaces;
using System.Data;
using System.Text;

namespace InvoiceSystem.Services.Implementations
{
    public class InvoiceService : IInvoiceService
    {
        private readonly DapperContext _ctx;
        private readonly IEmailService _email;

        public InvoiceService(DapperContext ctx, IEmailService email)
        {
            _ctx = ctx;
            _email = email;
        }

        public async Task<int> AddInvoiceAsync(AddInvoiceDto dto)
        {
            using var conn = _ctx.CreateConnection();
            await conn.OpenAsync();
            using var tx = conn.BeginTransaction();

            try
            {
                // Calculate totals
                decimal subTotal = 0m;
                decimal totalDiscount = 0m;

                foreach (var it in dto.Items)
                {
                    var line = it.Quantity * it.Rate;
                    decimal discountFromPercent = Math.Round(line * (it.DiscountPercent / 100m), 2);
                    var discount = it.DiscountAmount > 0 ? it.DiscountAmount : discountFromPercent;
                    subTotal += line;
                    totalDiscount += discount;
                }

                var totalAmount = subTotal - totalDiscount;

                var insertInvoiceSql = @"INSERT INTO Invoices (CustomerId, InvoiceNumber, SubTotal, TotalDiscount, TotalAmount)
                                         OUTPUT INSERTED.InvoiceId
                                         VALUES (@CustomerId, @InvoiceNumber, @SubTotal, @TotalDiscount, @TotalAmount);";

                var invoiceId = await conn.ExecuteScalarAsync<int>(insertInvoiceSql, new
                {
                    dto.CustomerId,
                    dto.InvoiceNumber,
                    SubTotal = subTotal,
                    TotalDiscount = totalDiscount,
                    TotalAmount = totalAmount
                }, tx);

                var insertItemSql = @"INSERT INTO InvoiceItems
                    (InvoiceId, Description, Quantity, Rate, DiscountPercent, DiscountAmount, LineTotal)
                    VALUES (@InvoiceId, @Description, @Quantity, @Rate, @DiscountPercent, @DiscountAmount, @LineTotal);";

                foreach (var it in dto.Items)
                {
                    var line = it.Quantity * it.Rate;
                    decimal discountFromPercent = Math.Round(line * (it.DiscountPercent / 100m), 2);
                    var discount = it.DiscountAmount > 0 ? it.DiscountAmount : discountFromPercent;
                    var lineTotal = line - discount;

                    await conn.ExecuteAsync(insertItemSql, new
                    {
                        InvoiceId = invoiceId,
                        it.Description,
                        it.Quantity,
                        it.Rate,
                        it.DiscountPercent,
                        DiscountAmount = discount,
                        LineTotal = lineTotal
                    }, tx);
                }

                tx.Commit();

                // Optional: fetch customer email and send email (best-effort)
                var customer = await conn.QueryFirstOrDefaultAsync<dynamic>(
                    "SELECT FullName, Email FROM Customers WHERE CustomerId = @Id", new { Id = dto.CustomerId });

                if (customer != null && !string.IsNullOrEmpty((string)customer.Email))
                {
                    var html = GenerateInvoiceHtml(invoiceId, dto.InvoiceNumber, subTotal, totalDiscount, totalAmount, dto.Items);
                    await _email.SendInvoiceEmailAsync(customer.Email, $"Invoice {dto.InvoiceNumber}", html);
                }

                return invoiceId;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public async Task<bool> EditInvoiceAsync(EditInvoiceDto dto)
        {
            using var conn = _ctx.CreateConnection();
            await conn.OpenAsync();
            using var tx = conn.BeginTransaction();
            try
            {
                // Simple approach: remove existing items and re-insert
                await conn.ExecuteAsync("DELETE FROM InvoiceItems WHERE InvoiceId = @Id", new { Id = dto.InvoiceId }, tx);

                decimal subTotal = 0m;
                decimal totalDiscount = 0m;

                foreach (var it in dto.Items)
                {
                    var line = it.Quantity * it.Rate;
                    decimal discountFromPercent = Math.Round(line * (it.DiscountPercent / 100m), 2);
                    var discount = it.DiscountAmount > 0 ? it.DiscountAmount : discountFromPercent;
                    subTotal += line;
                    totalDiscount += discount;

                    await conn.ExecuteAsync(@"INSERT INTO InvoiceItems
                        (InvoiceId, Description, Quantity, Rate, DiscountPercent, DiscountAmount, LineTotal)
                        VALUES (@InvoiceId, @Description, @Quantity, @Rate, @DiscountPercent, @DiscountAmount, @LineTotal)",
                        new
                        {
                            InvoiceId = dto.InvoiceId,
                            it.Description,
                            it.Quantity,
                            it.Rate,
                            it.DiscountPercent,
                            DiscountAmount = discount,
                            LineTotal = line - discount
                        }, tx);
                }

                var totalAmount = subTotal - totalDiscount;

                await conn.ExecuteAsync(@"UPDATE Invoices
                                         SET SubTotal = @SubTotal, TotalDiscount = @TotalDiscount, TotalAmount = @TotalAmount, Status = @Status
                                         WHERE InvoiceId = @InvoiceId",
                                         new { SubTotal = subTotal, TotalDiscount = totalDiscount, TotalAmount = totalAmount, Status = dto.Status ?? "ACTIVE", InvoiceId = dto.InvoiceId }, tx);

                tx.Commit();
                return true;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public async Task<bool> VoidInvoiceAsync(int invoiceId)
        {
            using var conn = _ctx.CreateConnection();
            var affected = await conn.ExecuteAsync("UPDATE Invoices SET Status = 'VOID' WHERE InvoiceId = @Id", new { Id = invoiceId });
            return affected > 0;
        }

        public async Task<IEnumerable<Invoice>> SearchInvoiceAsync(SearchInvoiceDto dto)
        {
            using var conn = _ctx.CreateConnection();
            var results = await conn.QueryAsync<Invoice, InvoiceItem, Invoice>(
                @"SELECT i.*, ii.ItemId, ii.Description, ii.Quantity, ii.Rate, ii.DiscountPercent, ii.DiscountAmount, ii.LineTotal
                  FROM Invoices i
                  LEFT JOIN InvoiceItems ii ON i.InvoiceId = ii.InvoiceId
                  WHERE (@CustomerId IS NULL OR i.CustomerId = @CustomerId)
                    AND (@InvoiceNumber IS NULL OR i.InvoiceNumber = @InvoiceNumber)
                    AND (@StartDate IS NULL OR i.InvoiceDate >= @StartDate)
                    AND (@EndDate IS NULL OR i.InvoiceDate <= @EndDate)
                  ORDER BY i.InvoiceDate DESC;",
                (inv, item) =>
                {
                    if (item != null)
                    {
                        inv.Items.Add(item);
                    }
                    return inv;
                },
                new { dto.CustomerId, dto.InvoiceNumber, dto.StartDate, dto.EndDate },
                splitOn: "ItemId"
            );

            // Dapper multi-mapping returns repeated invoices; group them
            var grouped = results.GroupBy(r => r.InvoiceId).Select(g =>
            {
                var first = g.First();
                first.Items = g.SelectMany(x => x.Items).Where(x => x != null).ToList();
                return first;
            });

            return grouped;
        }

        private string GenerateInvoiceHtml(int invoiceId, string invoiceNumber, decimal subtotal, decimal discount, decimal total, List<InvoiceItemDto> items)
        {
            var sb = new StringBuilder();
            sb.Append($"<h2>Invoice #{invoiceNumber}</h2>");
            sb.Append($"<p>Invoice ID: {invoiceId}</p>");
            sb.Append("<table border='1' cellpadding='6' cellspacing='0'><tr><th>Description</th><th>Qty</th><th>Rate</th><th>Discount</th><th>Line</th></tr>");
            foreach (var it in items)
            {
                var line = it.Quantity * it.Rate;
                decimal discFromPercent = Math.Round(line * (it.DiscountPercent / 100m), 2);
                var disc = it.DiscountAmount > 0 ? it.DiscountAmount : discFromPercent;
                sb.Append($"<tr><td>{it.Description}</td><td>{it.Quantity}</td><td>{it.Rate}</td><td>{disc}</td><td>{line - disc}</td></tr>");
            }
            sb.Append("</table>");
            sb.Append($"<h3>Subtotal: {subtotal:C}</h3>");
            sb.Append($"<h3>Discount: {discount:C}</h3>");
            sb.Append($"<h2>Total: {total:C}</h2>");
            return sb.ToString();
        }
    }
}
