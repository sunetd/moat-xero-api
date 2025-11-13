# Webhook Invoice Data Extraction

This document explains how to extract specific invoice fields (invoice_number, issue_date, due_date, contact, total) from Xero webhook payloads.

## Overview

The webhook receiver now includes functionality to extract detailed invoice information when invoice events are received. The system supports both mock data (for testing) and real Xero API integration (for production).

## Extracted Fields

When an invoice webhook is received, the following fields are extracted:

- **InvoiceNumber**: The invoice number (e.g., "INV-20240101-ABC123")
- **IssueDate**: The date the invoice was issued
- **DueDate**: The payment due date
- **ContactName**: The name of the contact/customer (tenant information)
- **Total**: The total amount of the invoice

## Configuration

### appsettings.json

```json
{
  "WebhookSettings": {
    "XeroSignature": "x-xero-signature",
 "WebhookKey": "your-webhook-key-here",
    "UseMockInvoiceExtractor": true
  }
}
```

- Set `UseMockInvoiceExtractor` to `true` for testing with mock data
- Set `UseMockInvoiceExtractor` to `false` to use real Xero API integration

## Implementation Options

### 1. Mock Implementation (Testing)

The `MockInvoiceDataExtractor` generates sample data for testing purposes:

- Creates realistic-looking invoice numbers
- Generates sample dates and amounts
- Useful for development and testing without API credentials

### 2. Real Xero API Integration (Production)

The `XeroApiInvoiceDataExtractor` integrates with the actual Xero API:

- Requires Xero API credentials and OAuth2 setup
- Fetches real invoice data from Xero
- Needs the `Xero.NetStandard.OAuth2` NuGet package

## Setting Up Real Xero API Integration

### 1. Install Required Package

```bash
dotnet add package Xero.NetStandard.OAuth2
```

### 2. Configure OAuth2 Authentication

- Create a Xero app in the [Xero Developer Portal](https://developer.xero.com)
- Obtain your Client ID and Client Secret
- Set up OAuth2 flow to get access tokens for each tenant

### 3. Update Configuration

Add your Xero API credentials to `appsettings.json`:

```json
{
  "WebhookSettings": {
    "XeroSignature": "x-xero-signature",
    "WebhookKey": "your-webhook-key",
    "UseMockInvoiceExtractor": false
  },
  "XeroApi": {
    "ClientId": "your-client-id",
    "ClientSecret": "your-client-secret",
"RedirectUri": "your-redirect-uri"
  }
}
```

### 4. Implement Token Management

You'll need to implement:
- OAuth2 authorization flow
- Token storage and retrieval per tenant
- Token refresh mechanism

## Usage Example

When an invoice webhook is received, the system automatically:

1. Verifies the webhook signature
2. Extracts the tenant ID and invoice ID from the payload
3. Calls the configured data extractor service
4. Logs the extracted invoice fields
5. Makes the data available for further processing

The extracted data is logged in this format:

```
Invoice data extracted - Number: INV-20240101-ABC123, IssueDate: 2024-01-01, DueDate: 2024-01-31, Contact: Sample Customer, Total: 1250.00
```

## Processing the Extracted Data

The extracted invoice data can be used for various purposes:

- **Database Storage**: Save invoice details to your local database
- **Integration**: Send data to external systems or APIs
- **Notifications**: Trigger email or SMS notifications
- **Business Logic**: Apply custom processing rules based on invoice data
- **Analytics**: Collect data for reporting and analytics

## Error Handling

The system includes comprehensive error handling:

- Invalid webhook signatures are rejected
- API failures are logged with detailed error information
- Extraction errors don't stop the webhook processing
- Failed extractions are logged for troubleshooting

## Testing

### With Mock Data

1. Set `UseMockInvoiceExtractor: true` in appsettings.json
2. Send a test webhook to your endpoint
3. Check the logs for extracted mock invoice data

### With Webhook Tools

You can test the webhook endpoint using tools like:
- Ngrok (for local testing)
- Postman (for manual webhook simulation)
- Xero's webhook testing tools

## Troubleshooting

### Common Issues

1. **Webhook Signature Verification Fails**
   - Check that your webhook key matches the one configured in Xero
   - Ensure the signature header is being passed correctly

2. **Invoice Data Not Extracted**
   - Verify the tenant ID and invoice ID are valid
   - Check API credentials and permissions
   - Review error logs for specific API failures

3. **Service Registration Errors**
   - Ensure all required services are registered in Startup.cs
   - Check for missing dependencies or circular references

### Logging

The system logs detailed information about:
- Webhook receipt and signature verification
- Invoice data extraction attempts
- API calls and responses
- Errors and exceptions

Check the application logs for troubleshooting information.