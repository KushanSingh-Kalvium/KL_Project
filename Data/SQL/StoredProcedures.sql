USE InvoiceDB;
GO

CREATE PROCEDURE SearchInvoice
    @CustomerId INT = NULL,
    @InvoiceNumber VARCHAR(50) = NULL,
    @StartDate DATE = NULL,
    @EndDate DATE = NULL
AS
BEGIN
    SELECT i.*, c.FullName, c.Email
    FROM Invoices i
    JOIN Customers c ON i.CustomerId = c.CustomerId
    WHERE (@CustomerId IS NULL OR i.CustomerId = @CustomerId)
      AND (@InvoiceNumber IS NULL OR i.InvoiceNumber = @InvoiceNumber)
      AND (@StartDate IS NULL OR i.InvoiceDate >= @StartDate)
      AND (@EndDate IS NULL OR i.InvoiceDate <= @EndDate)
    ORDER BY i.InvoiceDate DESC;
END
GO
