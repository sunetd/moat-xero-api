using System;

namespace XeroWebhooks.DTO
{
    /// <summary>
    /// Final payload structure for contact data to be sent to Supabase
    /// </summary>
    public class SupabaseContactPayload
    {
// Primary contact data
   public string ContactName { get; set; }
        public Guid ContactId { get; set; }
 public Guid TenantId { get; set; }
     
        // Webhook event information
 public string EventType { get; set; } // "Create" or "Update"
       public DateTime EventTimestamp { get; set; }
        public string ResourceUrl { get; set; }
        
// Processing metadata
   public DateTime ProcessedAt { get; set; }
     public string ProcessedBy { get; set; } = "Xero-Webhook-Receiver";
        public string Status { get; set; } = "processed";
    }
}