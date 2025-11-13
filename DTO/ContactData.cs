using System;

namespace XeroWebhooks.DTO
{
    public class ContactData
    {
        public string ContactName { get; set; }
    public Guid ContactId { get; set; }
        public Guid TenantId { get; set; }
    }
}