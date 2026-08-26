using UsageBilling.Application.Services.Pricing;
using Microsoft.EntityFrameworkCore;
using UsageBilling.Application.Services;
using UsageBilling.Infrastructure;
using UsageBilling.Infrastructure.Data;
using UsageBilling.Infrastructure.Seeding;

var builder = WebApplication.CreateBuilder(args);
Console.WriteLine(
    $"WEBHOOK SECRET LOADED: {builder.Configuration["Stripe:WebhookSecret"]}"
);
builder.Services.AddControllers();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddScoped<IMeteringService, MeteringService>();

builder.Services.AddScoped<IUsageQueryService, UsageQueryService>();

builder.Services.AddScoped<
    ITokenPricingService,
    TokenPricingService>();

builder.Services.AddScoped<IBillingService, BillingService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await DbSeeder.SeedAsync(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();
app.MapGet("/billing/success", () =>
    Results.Content(
        "<h1>Payment Successful!</h1><p>Your subscription has been activated.</p>",
        "text/html"));

app.MapGet("/billing/cancel", () =>
    Results.Content(
        "<h1>Payment Cancelled</h1><p>Your payment was cancelled.</p>",
        "text/html"));
app.Run();
