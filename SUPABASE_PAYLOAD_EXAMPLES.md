# Supabase Edge Function Payload Examples

This document shows the exact JSON payloads that will be generated and ready to send to your Supabase edge function.

## Invoice Payload Example

When an invoice webhook is received and processed, the following JSON payload will be generated:

```json
{
  "invoiceNumber": "INV-20240315-ABC12345",
  "issueDate": "2024-03-15T00:00:00",
  "dueDate": "2024-04-14T00:00:00",
  "contactName": "Sample Customer Ltd",
  "total": 1250.00,
  "invoiceId": "c7c37b83-ac95-45a4-82fa-1fa6d109923e",
  "tenantId": "12345678-1234-1234-1234-123456789012",
  "tenantType": "ORGANISATION",
  "eventType": "Create",
  "eventTimestamp": "2024-03-15T10:30:45.123Z",
  "resourceUrl": "https://api.xero.com/api.xro/2.0/Invoices/c7c37b83-ac95-45a4-82fa-1fa6d109923e",
  "processedAt": "2024-03-15T10:31:02.456Z",
  "processedBy": "Xero-Webhook-Receiver",
  "status": "ready_for_supabase",
  "currency": "USD",
  "formattedTotal": "$1,250.00",
  "formattedIssueDate": "2024-03-15",
  "formattedDueDate": "2024-04-14",
  "isOverdue": false,
  "daysUntilDue": 30,
  "isHighValue": false
}
```

## Contact Payload Example

When a contact webhook is received and processed:

```json
{
  "contactName": "New Customer ABC",
  "contactId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "tenantId": "12345678-1234-1234-1234-123456789012",
  "eventType": "Update",
  "eventTimestamp": "2024-03-15T14:22:18.456Z",
  "resourceUrl": "https://api.xero.com/api.xro/2.0/Contacts/a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "processedAt": "2024-03-15T14:22:35.789Z",
  "processedBy": "Xero-Webhook-Receiver",
  "status": "ready_for_supabase"
}
```

## High-Value Invoice Example

For invoices over $10,000:

```json
{
  "invoiceNumber": "INV-20240315-XYZ98765",
  "issueDate": "2024-03-15T00:00:00",
  "dueDate": "2024-03-30T00:00:00",
  "contactName": "Enterprise Client Corp",
  "total": 25750.00,
  "invoiceId": "d8e94f72-bc06-56b5-93gb-2gb7e220934f",
  "tenantId": "12345678-1234-1234-1234-123456789012",
  "tenantType": "ORGANISATION",
  "eventType": "Create",
  "eventTimestamp": "2024-03-15T11:45:30.789Z",
  "resourceUrl": "https://api.xero.com/api.xro/2.0/Invoices/d8e94f72-bc06-56b5-93gb-2gb7e220934f",
  "processedAt": "2024-03-15T11:46:01.234Z",
  "processedBy": "Xero-Webhook-Receiver",
  "status": "ready_for_supabase",
  "currency": "USD",
  "formattedTotal": "$25,750.00",
  "formattedIssueDate": "2024-03-15",
  "formattedDueDate": "2024-03-30",
  "isOverdue": false,
  "daysUntilDue": 15,
  "isHighValue": true
}
```

## Overdue Invoice Example

For invoices that are past due:

```json
{
  "invoiceNumber": "INV-20240201-LATE456",
  "issueDate": "2024-02-01T00:00:00",
  "dueDate": "2024-02-29T00:00:00",
  "contactName": "Late Paying Customer",
  "total": 850.00,
  "invoiceId": "f9g05h83-cd17-67c6-a4hb-3hc8f331045g",
"tenantId": "12345678-1234-1234-1234-123456789012",
  "tenantType": "ORGANISATION",
  "eventType": "Update",
  "eventTimestamp": "2024-03-15T16:20:15.123Z",
  "resourceUrl": "https://api.xero.com/api.xro/2.0/Invoices/f9g05h83-cd17-67c6-a4hb-3hc8f331045g",
  "processedAt": "2024-03-15T16:20:32.456Z",
  "processedBy": "Xero-Webhook-Receiver",
  "status": "ready_for_supabase",
  "currency": "USD",
  "formattedTotal": "$850.00",
  "formattedIssueDate": "2024-02-01",
  "formattedDueDate": "2024-02-29",
  "isOverdue": true,
  "daysUntilDue": -15,
  "isHighValue": false
}
```

## Key Fields Explanation

### Primary Invoice Fields (Your Requested Fields)
- `invoiceNumber`: The invoice number from Xero
- `issueDate`: When the invoice was issued
- `dueDate`: When payment is due
- `contactName`: Customer/tenant name
- `total`: Invoice total amount

### Metadata Fields
- `invoiceId`: Unique identifier for the invoice
- `tenantId`: Xero organization identifier
- `tenantType`: Usually "ORGANISATION"

### Webhook Event Info
- `eventType`: "Create" or "Update"
- `eventTimestamp`: When the event occurred in Xero
- `resourceUrl`: Direct API link to the resource

### Processing Info
- `processedAt`: When your webhook processed the data
- `processedBy`: Your system identifier
- `status`: Processing status

### Convenience Fields
- `formattedTotal`: Currency-formatted amount
- `formattedIssueDate`/`formattedDueDate`: Date strings in YYYY-MM-DD format
- `isOverdue`: Boolean indicating if payment is overdue
- `daysUntilDue`: Number of days until/since due (negative if overdue)
- `isHighValue`: Boolean for invoices over $10,000

## Supabase Table Schema Suggestion

Based on these payloads, here's a suggested Supabase table schema:

### Invoices Table
```sql
CREATE TABLE invoices (
  id UUID DEFAULT gen_random_uuid() PRIMARY KEY,
  invoice_number VARCHAR NOT NULL,
  issue_date DATE,
  due_date DATE,
  contact_name VARCHAR,
  total DECIMAL(10,2),
  invoice_id UUID NOT NULL UNIQUE,
  tenant_id UUID NOT NULL,
  tenant_type VARCHAR,
  event_type VARCHAR,
  event_timestamp TIMESTAMPTZ,
  resource_url VARCHAR,
  processed_at TIMESTAMPTZ DEFAULT NOW(),
  processed_by VARCHAR DEFAULT 'Xero-Webhook-Receiver',
  status VARCHAR DEFAULT 'processed',
  currency VARCHAR DEFAULT 'USD',
  is_overdue BOOLEAN,
  days_until_due INTEGER,
  is_high_value BOOLEAN,
  created_at TIMESTAMPTZ DEFAULT NOW(),
  updated_at TIMESTAMPTZ DEFAULT NOW()
);
```

### Contacts Table
```sql
CREATE TABLE contacts (
  id UUID DEFAULT gen_random_uuid() PRIMARY KEY,
  contact_name VARCHAR NOT NULL,
  contact_id UUID NOT NULL UNIQUE,
  tenant_id UUID NOT NULL,
  event_type VARCHAR,
  event_timestamp TIMESTAMPTZ,
  resource_url VARCHAR,
  processed_at TIMESTAMPTZ DEFAULT NOW(),
  processed_by VARCHAR DEFAULT 'Xero-Webhook-Receiver',
  status VARCHAR DEFAULT 'processed',
  created_at TIMESTAMPTZ DEFAULT NOW(),
  updated_at TIMESTAMPTZ DEFAULT NOW()
);
```

## How to Use in Your Supabase Edge Function

Your Supabase edge function will receive HTTP POST requests with these JSON payloads. You can handle them like this:

```typescript
// Example Supabase edge function
import { serve } from "https://deno.land/std@0.168.0/http/server.ts"
import { createClient } from 'https://esm.sh/@supabase/supabase-js@2'

serve(async (req) => {
  if (req.method === 'POST') {
    const payload = await req.json()
    
    // Determine if it's an invoice or contact
    if (payload.invoiceNumber) {
      // Handle invoice payload
      const { data, error } = await supabase
        .from('invoices')
        .upsert(payload, { onConflict: 'invoice_id' })
    } else if (payload.contactName) {
   // Handle contact payload
      const { data, error } = await supabase
        .from('contacts')
     .upsert(payload, { onConflict: 'contact_id' })
    }
    
    return new Response('Success', { status: 200 })
  }
})
```