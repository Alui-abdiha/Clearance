using ClearanceManagementSystem.Models;
using System;
using System.Linq;

namespace ClearanceManagementSystem.Services {
    public class NotificationService
    {
        private readonly AppDbContext _context;

        public NotificationService()
        {
            _context = new AppDbContext();
        }

        public void SendInvoiceCreated(int invoiceId)
        {
            var invoice = _context.Invoices
                .Include("Client")
                .FirstOrDefault(i => i.InvoiceID == invoiceId);

            if (invoice == null || invoice.Client == null) return;

            string email = invoice.Client.Email;
            string phone = invoice.Client.Phone;

            string subject = $"Invoice {invoice.InvoiceNo}";
            string body = $"Dear {invoice.Client.ClientName}, your invoice {invoice.InvoiceNo} for amount ${invoice.TotalAmount:N2} has been created.";

            if (!string.IsNullOrWhiteSpace(email))
                SendEmail(email, subject, body, invoice.ClientID, invoiceId: invoice.InvoiceID);

            if (!string.IsNullOrWhiteSpace(phone))
                SendSms(phone, body, invoice.ClientID, invoiceId: invoice.InvoiceID);
        }

        public void SendReceiptCreated(int receiptId)
        {
            var receipt = _context.Receipts
                .Include("Invoice")
                .Include("Invoice.Client")
                .FirstOrDefault(r => r.ReceiptID == receiptId);

            if (receipt == null || receipt.Invoice?.Client == null) return;

            string phone = receipt.Invoice.Client.Phone;
            string email = receipt.Invoice.Client.Email;

            string subject = $"Receipt {receipt.DisplayId}";
            string body = $"Payment of ${receipt.AmountPaid:N2} has been received for invoice {receipt.Invoice.InvoiceNo}. Thank you.";

            if (!string.IsNullOrWhiteSpace(phone))
                SendSms(phone, body, receipt.Invoice.Client.ClientID, receiptId: receipt.ReceiptID, invoiceId: receipt.InvoiceID);

            if (!string.IsNullOrWhiteSpace(email))
                SendEmail(email, subject, body, receipt.Invoice.Client.ClientID, receiptId: receipt.ReceiptID, invoiceId: receipt.InvoiceID);
        }

        private void SendEmail(string to, string subject, string body, int? clientId = null, int? invoiceId = null, int? receiptId = null)
        {
            // real SMTP/SendGrid logic here
            SaveLog("Email", to, subject, body, "Sent", clientId, invoiceId, receiptId, null);
        }

        private void SendSms(string to, string body, int? clientId = null, int? invoiceId = null, int? receiptId = null)
        {
            // real SMS provider logic here
            SaveLog("SMS", to, null, body, "Sent", clientId, invoiceId, receiptId, null);
        }

        private void SaveLog(string channel, string recipient, string subject, string body, string status,
            int? clientId, int? invoiceId, int? receiptId, string error)
        {
            _context.CommunicationLogs.Add(new CommunicationLog
            {
                Channel = channel,
                Recipient = recipient,
                Subject = subject,
                MessageBody = body,
                Status = status,
                ClientID = clientId,
                InvoiceID = invoiceId,
                ReceiptID = receiptId,
                SentAt = DateTime.Now,
                ErrorMessage = error,
                CreatedAt = DateTime.Now
            });

            _context.SaveChanges();
        }
    }
}
