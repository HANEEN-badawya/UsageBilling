# UsageBilling

A multi-tenant usage-based billing API built with **.NET 8**, **PostgreSQL**, **Entity Framework Core**, and **Stripe**.

## Overview

UsageBilling provides an API for managing tenants, plans, usage metering, pricing, and subscription billing.

The project integrates Stripe Checkout for subscription payments and Stripe Webhooks for reliable subscription lifecycle synchronization.

## Tech Stack

* .NET 8 / ASP.NET Core Web API
* Entity Framework Core
* PostgreSQL 16
* Docker
* Stripe API
* Stripe Checkout
* Stripe Webhooks
* Swagger / OpenAPI

## Architecture

The solution is organized into four main projects:

```text
UsageBilling
├── src
│   ├── UsageBilling.Domain
│   ├── UsageBilling.Application
│   ├── UsageBilling.Infrastructure
│   └── UsageBilling.Api
```

### Domain

Contains the core entities and enums such as:

* Tenant
* Plan
* Subscription
* Usage
* StripeEvent

### Application

Contains application services and business logic interfaces, including:

* Usage metering
* Usage querying
* Token pricing
* Billing

### Infrastructure

Contains:

* PostgreSQL / EF Core database access
* Entity configurations
* Migrations
* Seed data
* Stripe billing implementation

### API

Contains:

* Controllers
* HTTP endpoints
* Stripe webhook handling
* Swagger configuration

## Requirements

* .NET 8 SDK
* Docker
* Stripe account
* Stripe CLI

## Configuration

Configure the application in:

```text
src/UsageBilling.Api/appsettings.Development.json
```

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=usage_billing;Username=postgres;Password=postgres"
  },
  "Stripe": {
    "SecretKey": "YOUR_STRIPE_SECRET_KEY",
    "WebhookSecret": "YOUR_STRIPE_WEBHOOK_SECRET",
    "ProPriceId": "YOUR_STRIPE_PRICE_ID"
  }
}
```

**Do not commit real Stripe secret keys to GitHub.**

## Running PostgreSQL

Start the PostgreSQL container used by the project:

```bash
docker start task-postgres
```

Verify it is running:

```bash
docker ps
```

## Running the API

From the project root:

```bash
cd ~/UsageBilling
dotnet run --project src/UsageBilling.Api
```

The API runs on:

```text
http://localhost:5230
```

Swagger:

```text
http://localhost:5230/swagger
```

## Database

EF Core migrations are included in:

```text
src/UsageBilling.Infrastructure/Migrations
```

To apply migrations:

```bash
dotnet ef database update \
  --project src/UsageBilling.Infrastructure \
  --startup-project src/UsageBilling.Api
```

## Billing Flow

The Stripe billing flow works as follows:

```text
Tenant
  ↓
POST /api/billing/checkout
  ↓
Stripe Checkout Session
  ↓
Test Payment
  ↓
checkout.session.completed
  ↓
Stripe Webhook
  ↓
Subscription activated
  ↓
PostgreSQL
```

The tenant ID is stored in the Checkout Session metadata so the webhook can identify the local tenant.

## Checkout Endpoint

```http
POST /api/billing/checkout
X-Tenant-Id: <tenant-id>
```

Example:

```bash
curl -i -X POST \
  http://localhost:5230/api/billing/checkout \
  -H "X-Tenant-Id: ad7111fc-02ec-4d96-b58d-f21068ac6a12"
```

The endpoint returns a Stripe Checkout URL:

```json
{
  "checkoutUrl": "https://checkout.stripe.com/..."
}
```

## Stripe Webhook

Webhook endpoint:

```text
POST /api/webhooks/stripe
```

The webhook verifies the Stripe signature using the configured webhook secret.

Supported events include:

* `checkout.session.completed`
* `customer.subscription.updated`
* `customer.subscription.deleted`

Stripe event IDs are stored in the database to prevent duplicate processing.

## Testing Stripe

Run Stripe CLI:

```bash
stripe listen --forward-to localhost:5230/api/webhooks/stripe
```

Then create a checkout session using the API and complete the payment through Stripe Checkout.

For Stripe test mode, a standard test card can be used:

```text
4242 4242 4242 4242
```

Use any future expiration date and any valid three-digit CVC.

## Verification

The integration was tested successfully with:

* Stripe Checkout session creation
* Stripe test payment
* Stripe webhook delivery
* `checkout.session.completed`
* Subscription activation
* PostgreSQL persistence
* Stripe event persistence
* Webhook response `200 OK`

## Security

Stripe secret keys and webhook secrets must not be committed to source control.

For production, secrets should be provided through environment variables or a secure secret-management system.

## Project Status

**Status: Completed**

The core usage billing and Stripe subscription workflow is implemented and tested end-to-end.
