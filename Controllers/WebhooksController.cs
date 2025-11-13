using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using XeroWebhooks.DTO;
using System.Collections.Concurrent;
using System.ComponentModel;
using Newtonsoft.Json;
using Microsoft.Extensions.Logging;
using XeroWebhooks.Services;

namespace XeroNetStandardWebhooks.Controllers
{

    [Route("/webhooks")]
    public class WebhooksController : Controller
    {
        private readonly IOptions<WebhookSettings> webhookSettings;
        private readonly ILogger<WebhooksController> logger;
     private readonly IInvoiceDataExtractor invoiceDataExtractor;
      private readonly IInvoiceDataProcessor invoiceDataProcessor;
        private readonly ISupabasePayloadService supabasePayloadService;
      private readonly ConcurrentQueue<Payload> payloadQueue = new ConcurrentQueue<Payload>();

        private BackgroundWorker _ProcessPayloadWorker = new BackgroundWorker();

    public WebhooksController(
          IOptions<WebhookSettings> webhookSettings, 
   ILogger<WebhooksController> logger, 
  IInvoiceDataExtractor invoiceDataExtractor, 
       IInvoiceDataProcessor invoiceDataProcessor,
            ISupabasePayloadService supabasePayloadService)
        {
            this.webhookSettings = webhookSettings;
            this.logger = logger;
     this.invoiceDataExtractor = invoiceDataExtractor;
    this.invoiceDataProcessor = invoiceDataProcessor;
            this.supabasePayloadService = supabasePayloadService;

  // Configure background worker 
            _ProcessPayloadWorker.WorkerSupportsCancellation = true;
  _ProcessPayloadWorker.DoWork += ProcessPayloadWorker_DoWork;
}

        // Method called when webhook notification sent
        [HttpPost]
        public async Task<IActionResult> Index()
        {
            try
            {
                var payloadString = await GetRequestBody();
                var signature = Request.Headers[webhookSettings.Value.XeroSignature].FirstOrDefault();

                logger.LogInformation("Received webhook payload. Has signature: {HasSignature}", !string.IsNullOrEmpty(signature));

                // ALWAYS verify signature first - even for intent verification
                if (!VerifySignature(payloadString, signature))
                {
                    logger.LogWarning("Webhook signature verification failed");
                    return Unauthorized("Invalid signature");
                }

                // Check if this is an intent verification (usually has empty or test payload)
                if (string.IsNullOrEmpty(payloadString) || payloadString.Trim() == "{}" || IsIntentVerification(payloadString))
                {
                    logger.LogInformation("Intent verification request detected. Responding with 200 OK.");
                    return Ok("Intent verification successful");
                }

                // Valid signature and actual payload, enqueue to queue and start asynchronous processing
                try
                {
                    var payload = JsonConvert.DeserializeObject<Payload>(payloadString);
                    payloadQueue.Enqueue(payload);

                    // Only start worker if it's not already running
                    if (!_ProcessPayloadWorker.IsBusy)
                    {
                        _ProcessPayloadWorker.RunWorkerAsync();
                    }
                }
                catch (JsonException ex)
                {
                    logger.LogError(ex, "Failed to deserialize webhook payload");
                    // Still return 200 to prevent Xero from retrying invalid payloads
                }

                logger.LogInformation("Webhook processed successfully. Returned 200 OK");
                return Ok();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error processing webhook");
                // Return 200 to prevent Xero from retrying on temporary errors
                return Ok("Webhook received - processing error logged");
            }
        }
        // Check if this might be an intent verification request
        private bool IsIntentVerification(string payload)
        {
            // Intent verification often contains minimal or test data
            if (string.IsNullOrWhiteSpace(payload))
                return true;

            try
            {
                // Try to parse as JSON and check if it's a minimal test payload
                var json = JsonConvert.DeserializeObject<dynamic>(payload);

                // Common patterns for intent verification
                if (json?.events == null ||
                 (json.events is Newtonsoft.Json.Linq.JArray events && events.Count == 0))
                {
                    return true;
                }
            }
            catch
            {
                // If we can't parse it, might be a test string
                return true;
            }

            return false;
        }

        // Gets request body from HTML POST
        private async Task<string> GetRequestBody()
        {
            using (var reader = new StreamReader(Request.Body))
            {
                return await reader.ReadToEndAsync();
            }
        }

        // Validate webhook signature, signature must match hash of json payload using webhook key as the hash key
        private bool VerifySignature(string payload, string signature)
        {
            if (string.IsNullOrEmpty(signature))
            {
                logger.LogWarning("No signature provided in webhook request");
                return false;
            }

            try
            {
                var encoding = new System.Text.ASCIIEncoding();
                byte[] keyByte = encoding.GetBytes(webhookSettings.Value.WebhookKey);
                byte[] payloadByte = encoding.GetBytes(payload);

                using (var hmac = new HMACSHA256(keyByte))
                {
                    byte[] hashMessage = hmac.ComputeHash(payloadByte);
                    var hashMsg = Convert.ToBase64String(hashMessage);
                    return hashMsg == signature;
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error verifying webhook signature");
                return false;
            }
        }

        // Invokes background worker to process payload
        private async void ProcessPayloadWorker_DoWork(object sender, DoWorkEventArgs e)
        {
         await ProcessPayloadQueue();
      }

        // Use method to process payloads
        private async Task ProcessPayloadQueue()
        {
            while (payloadQueue.Count > 0)
            {
                if (payloadQueue.TryDequeue(out Payload payload))
                {
                    try
                    {
                        foreach (PayloadEvent payloadEvent in payload.Events)
                        {
                            // Add tenant-specific processing
                            logger.LogInformation("Processing event - TenantId: {TenantId}, Type: {EventType}, Category: {EventCategory}",
                              payloadEvent.TenantId, payloadEvent.EventType, payloadEvent.EventCategory);

                            // Route to tenant-specific handlers or databases
                            await ProcessEventForTenant(payloadEvent.TenantId, payloadEvent);
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Error processing individual payload");
                    }
                }
            }
        }

        // Process events for specific tenants
        private async Task ProcessEventForTenant(Guid tenantId, PayloadEvent payloadEvent)
        {
            try
            {
                logger.LogInformation("Processing event for tenant {TenantId}: {EventCategory}.{EventType}",
          tenantId, payloadEvent.EventCategory, payloadEvent.EventType);

                // TODO: Add tenant-specific business logic here
                // Examples:
                // - Route to tenant-specific database
                // - Apply tenant-specific processing rules
                // - Send notifications to tenant-specific endpoints
                // - Update tenant-specific caches or data stores

                switch (payloadEvent.EventCategory)
                {
                    case EventCategory.CONTACT:
                        await ProcessContactEvent(tenantId, payloadEvent);
                        break;
                    case EventCategory.INVOICE:
                        await ProcessInvoiceEvent(tenantId, payloadEvent);
                        break;
                    default:
                        logger.LogWarning("Unknown event category {EventCategory} for tenant {TenantId}",
                   payloadEvent.EventCategory, tenantId);
                        break;
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error processing event for tenant {TenantId}", tenantId);
            }
        }

        // Process contact-specific events for a tenant
        private async Task ProcessContactEvent(Guid tenantId, PayloadEvent payloadEvent)
 {
     logger.LogInformation("Processing contact event {EventType} for tenant {TenantId}, ResourceId: {ResourceId}",
    payloadEvent.EventType, tenantId, payloadEvent.ResourceId);

    try
 {
   // Extract the contact data
       var contactData = await invoiceDataExtractor.ExtractContactDataAsync(tenantId, payloadEvent.ResourceId);
      
       // Log the extracted contact information
  logger.LogInformation("Contact data extracted - Name: {ContactName}",
     contactData.ContactName);

     // Prepare final payload for Supabase
   var supabasePayloadJson = await supabasePayloadService.GetContactPayloadJsonAsync(contactData, payloadEvent);
            
logger.LogInformation("=== FINAL SUPABASE CONTACT PAYLOAD (READY TO SEND) ===");
            logger.LogInformation("{SupabasePayload}", supabasePayloadJson);
      logger.LogInformation("=== END SUPABASE CONTACT PAYLOAD ===");

// Process the extracted contact data (existing business logic)
 await invoiceDataProcessor.ProcessContactDataAsync(contactData);
       
            // TODO: Here you would send the supabasePayloadJson to your Supabase edge function
          // Example: await SendToSupabaseEdgeFunction(supabasePayloadJson);
  }
    catch (Exception ex)
    {
    logger.LogError(ex, "Error processing contact event for ResourceId: {ResourceId}", payloadEvent.ResourceId);
}
}

        // Process invoice-specific events for a tenant
      private async Task ProcessInvoiceEvent(Guid tenantId, PayloadEvent payloadEvent)
        {
       logger.LogInformation("Processing invoice event {EventType} for tenant {TenantId}, ResourceId: {ResourceId}",
    payloadEvent.EventType, tenantId, payloadEvent.ResourceId);

     try
  {
 // Extract the specific invoice fields requested
     var invoiceData = await invoiceDataExtractor.ExtractInvoiceDataAsync(tenantId, payloadEvent.ResourceId);
 
 // Log the extracted fields
 logger.LogInformation("Invoice data extracted - Number: {InvoiceNumber}, IssueDate: {IssueDate}, DueDate: {DueDate}, Contact: {ContactName}, Total: {Total}",
    invoiceData.InvoiceNumber, 
invoiceData.IssueDate?.ToString("yyyy-MM-dd"),
 invoiceData.DueDate?.ToString("yyyy-MM-dd"),
   invoiceData.ContactName,
  invoiceData.Total);

      // Prepare final payload for Supabase
     var supabasePayloadJson = await supabasePayloadService.GetInvoicePayloadJsonAsync(invoiceData, payloadEvent);
     
            logger.LogInformation("=== FINAL SUPABASE PAYLOAD (READY TO SEND) ===");
    logger.LogInformation("{SupabasePayload}", supabasePayloadJson);
      logger.LogInformation("=== END SUPABASE PAYLOAD ===");

     // Process the extracted invoice data (existing business logic)
       await invoiceDataProcessor.ProcessInvoiceDataAsync(invoiceData);
       
   // TODO: Here you would send the supabasePayloadJson to your Supabase edge function
            // Example: await SendToSupabaseEdgeFunction(supabasePayloadJson);
 }
catch (Exception ex)
   {
     logger.LogError(ex, "Error processing invoice event for ResourceId: {ResourceId}", payloadEvent.ResourceId);
    }

 await Task.CompletedTask; // Placeholder for async operations
     }

      // Add a simple GET endpoint for testing connectivity
        [HttpGet]
        public IActionResult Get()
        {
            logger.LogInformation("GET request received on webhook endpoint");
            return Ok(new
            {
                status = "Webhook endpoint is active",
                timestamp = DateTime.UtcNow,
                message = "Ready to receive webhook notifications"
            });
        }
    }
}
