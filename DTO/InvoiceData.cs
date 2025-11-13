using System;

namespace XeroWebhooks.DTO
{
    public class InvoiceData
    {
   public string InvoiceNumber { get; set; }
        public DateTime? IssueDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string ContactName { get; set; }
        public decimal Total { get; set; }
        public Guid TenantId { get; set; }
   public Guid InvoiceId { get; set; }
    }
}