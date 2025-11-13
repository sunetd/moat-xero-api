using System;

namespace XeroWebhooks.DTO
{
    /// <summary>
    /// Final payload structure ready to be sent to Supabase edge function
    /// Contains all extracted invoice data plus metadata
    /// </summary>
    public class SupabaseInvoicePayload
    {
        // Primary invoice data (the fields you requested)
        public string InvoiceNumber { get; set; }
        public DateTime? IssueDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string ContactName { get; set; }
  public decimal Total { get; set; }
        
        // Additional metadata
   public Guid InvoiceId { get; set; }
     public Guid TenantId { get; set; }
        public string TenantType { get; set; }
        
        // Webhook event information
        public string EventType { get; set; } // "Create" or "Update"
   public DateTime EventTimestamp { get; set; }
        public string ResourceUrl { get; set; }
 
     // Processing metadata
        public DateTime ProcessedAt { get; set; }
        public string ProcessedBy { get; set; } = "Xero-Webhook-Receiver";
public string Status { get; set; } = "processed";
 
        // Currency and formatting
        public string Currency { get; set; } = "USD"; // You can extract this from Xero API
        public string FormattedTotal => Total.ToString("C");
        public string FormattedIssueDate => IssueDate?.ToString("yyyy-MM-dd");
 public string FormattedDueDate => DueDate?.ToString("yyyy-MM-dd");
        
        // Additional business fields you might want
        public bool IsOverdue => DueDate.HasValue && DueDate.Value < DateTime.Now;
        public int? DaysUntilDue => DueDate.HasValue ? (int?)(DueDate.Value - DateTime.Now).TotalDays : null;
   public bool IsHighValue => Total > 10000;
 }
}