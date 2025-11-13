using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using XeroWebhooks.DTO;

namespace XeroWebhooks.Services
{
    /// <summary>
 /// Service for preparing data to be sent to Supabase edge functions
    /// Converts extracted invoice/contact data into Supabase-ready payloads
/// </summary>
    public interface ISupabasePayloadService
 {
        Task<SupabaseInvoicePayload> PrepareInvoicePayloadAsync(InvoiceData invoiceData, PayloadEvent webhookEvent);
 Task<SupabaseContactPayload> PrepareContactPayloadAsync(ContactData contactData, PayloadEvent webhookEvent);
  Task<string> GetInvoicePayloadJsonAsync(InvoiceData invoiceData, PayloadEvent webhookEvent);
        Task<string> GetContactPayloadJsonAsync(ContactData contactData, PayloadEvent webhookEvent);
    }

    public class SupabasePayloadService : ISupabasePayloadService
    {
  private readonly ILogger<SupabasePayloadService> _logger;

      public SupabasePayloadService(ILogger<SupabasePayloadService> logger)
        {
   _logger = logger;
 }

        public async Task<SupabaseInvoicePayload> PrepareInvoicePayloadAsync(InvoiceData invoiceData, PayloadEvent webhookEvent)
      {
       _logger.LogInformation("Preparing Supabase invoice payload for InvoiceNumber: {InvoiceNumber}", invoiceData.InvoiceNumber);

  var payload = new SupabaseInvoicePayload
      {
     // Primary invoice fields (the ones you requested)
    InvoiceNumber = invoiceData.InvoiceNumber,
      IssueDate = invoiceData.IssueDate,
    DueDate = invoiceData.DueDate,
 ContactName = invoiceData.ContactName,
            Total = invoiceData.Total,
    
   // Metadata
      InvoiceId = invoiceData.InvoiceId,
 TenantId = invoiceData.TenantId,
     TenantType = webhookEvent.TenantType.ToString(),
      
    // Webhook event information
     EventType = webhookEvent.EventType.ToString(),
          EventTimestamp = webhookEvent.EventDateUtc,
  ResourceUrl = webhookEvent.ResourceUrl,
       
  // Processing metadata
     ProcessedAt = DateTime.UtcNow,
            Status = "ready_for_supabase"
      };

       _logger.LogInformation("Supabase invoice payload prepared - ID: {InvoiceId}, Number: {InvoiceNumber}, Total: {Total}", 
     payload.InvoiceId, payload.InvoiceNumber, payload.Total);

   await Task.CompletedTask;
        return payload;
  }

    public async Task<SupabaseContactPayload> PrepareContactPayloadAsync(ContactData contactData, PayloadEvent webhookEvent)
   {
         _logger.LogInformation("Preparing Supabase contact payload for ContactName: {ContactName}", contactData.ContactName);

   var payload = new SupabaseContactPayload
        {
// Primary contact fields
        ContactName = contactData.ContactName,
ContactId = contactData.ContactId,
            TenantId = contactData.TenantId,
        
        // Webhook event information
     EventType = webhookEvent.EventType.ToString(),
            EventTimestamp = webhookEvent.EventDateUtc,
    ResourceUrl = webhookEvent.ResourceUrl,
            
   // Processing metadata
        ProcessedAt = DateTime.UtcNow,
Status = "ready_for_supabase"
        };

   _logger.LogInformation("Supabase contact payload prepared - ID: {ContactId}, Name: {ContactName}", 
       payload.ContactId, payload.ContactName);

await Task.CompletedTask;
        return payload;
 }

        public async Task<string> GetInvoicePayloadJsonAsync(InvoiceData invoiceData, PayloadEvent webhookEvent)
        {
     var payload = await PrepareInvoicePayloadAsync(invoiceData, webhookEvent);
var json = JsonConvert.SerializeObject(payload, Formatting.Indented);
     
        _logger.LogInformation("Invoice payload JSON prepared for Supabase transmission");
    _logger.LogDebug("Invoice payload JSON: {PayloadJson}", json);
    
       return json;
        }

     public async Task<string> GetContactPayloadJsonAsync(ContactData contactData, PayloadEvent webhookEvent)
  {
       var payload = await PrepareContactPayloadAsync(contactData, webhookEvent);
    var json = JsonConvert.SerializeObject(payload, Formatting.Indented);
       
     _logger.LogInformation("Contact payload JSON prepared for Supabase transmission");
     _logger.LogDebug("Contact payload JSON: {PayloadJson}", json);
     
        return json;
 }
    }
}