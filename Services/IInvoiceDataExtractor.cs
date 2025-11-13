using System;
using System.Threading.Tasks;
using XeroWebhooks.DTO;

namespace XeroWebhooks.Services
{
 public interface IInvoiceDataExtractor
    {
        Task<InvoiceData> ExtractInvoiceDataAsync(Guid tenantId, Guid invoiceId);
        Task<ContactData> ExtractContactDataAsync(Guid tenantId, Guid contactId);
    }
}