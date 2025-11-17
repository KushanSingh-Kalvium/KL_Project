🚀 Invoice Management System (ASP.NET Core + MS SQL + Dapper)

A full-featured backend-only Invoice Management System built as part of the Kalvium FDE Task.
This project includes secure API Key authorization, invoice CRUD operations, MS SQL database support, and HTML email notifications.

📑 Features
✔ Invoice Operations

Create Invoice

Edit Invoice

Void Invoice

Search Invoice (Customer, Invoice Number, Date Range)

✔ System Features

API Key Authorization (No JWT as per requirement)

Email Sending (HTML formatted invoice email)

MS SQL Server Database

Dapper ORM for optimal performance

Proper validations and error handling

✔ Bonus Tasks (Completed)

Email Notifications

Stored Procedures (Search Invoice)

Advanced API Security (API Key Middleware)

🏗 Project Architecture
InvoiceSystem/
│
├── Controllers/
│     └── InvoiceController.cs
│
├── Middleware/
│     └── ApiKeyAuth.cs
│
├── Data/
│     ├── DapperContext.cs
│     └── SQL/
│           ├── Tables.sql
│           └── StoredProcedures.sql
│
├── DTOs/
│     ├── Invoice/
│     └── Customer/
│
├── Models/
│
├── Services/
│     ├── Interfaces/
│     └── Implementations/
│
├── Utils/
│     └── EmailTemplates/
│
├── appsettings.json
└── Program.cs

🛢 Database Structure (MS SQL)
Customers Table

Stores master customer data.

Invoices Table

Stores invoice-level details:

Invoice number

Total amount

Discounts

Status

InvoiceItems Table

Stores item-wise details:

Rate

Quantity

Discount

Line totals

Stored Procedure

SearchInvoice handles filtering by:

Customer

Invoice number

Date range

🔐 API Key Authorization

Every API request must include the header:

X-API-KEY: 12345


The middleware validates this before allowing access.

📬 Email Notifications

When an invoice is created, an email is sent to the customer with:

Invoice Number

Line Items

Discounts

Final Total

Email uses MailKit + SMTP (Gmail App Password).

🧪 Testing

Testing includes:

Functional API Testing (Postman/Thunder Client)

Validation Testing

Error Handling Tests

Authorization Tests

Database Consistency Checks

Test Plan (Google Doc) and Test Case Sheet (Google Sheet) created as part of submission.

🔧 Tech Stack
Layer	Technology
API Framework	ASP.NET Core (.NET 8)
Database	MS SQL Server
ORM	Dapper
Email	MailKit / SMTP
Authorization	Custom API Key Middleware
IDE	VS Code
▶️ How to Run
1. Install Dependencies
dotnet restore

2. Configure Database

Create InvoiceDB using Tables.sql

Run stored procedures using StoredProcedures.sql

3. Update SMTP in appsettings.json
"Smtp": {
  "Host": "smtp.gmail.com",
  "Port": 587,
  "User": "your.email@gmail.com",
  "Pass": "your-app-password",
  "From": "no-reply@invoicesystem.com",
  "FromName": "Invoice System"
}

4. Run the API
dotnet run


API will start at:

https://localhost:7189

📌 API Endpoints
Method	Endpoint	Description
POST	/api/invoice/add	Create invoice
PUT	/api/invoice/edit	Edit invoice
PATCH	/api/invoice/void/{id}	Void invoice
POST	/api/invoice/search	Search invoices
📚 Test Plan & Test Cases

Included as part of submission:

Google Doc Test Plan

Google Sheet Test Cases

(Links provided in submission form)

✨ Bonus Feature Completed

✔ Email sending
✔ Stored Procedures
✔ Secure API-key based Authorization
