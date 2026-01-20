using PrD_Selection.Context;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<MyDbContext>();
builder.Services.AddCors();
var app = builder.Build();

app.UseCors(builder => builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

app.MapGet("/api/companies", (MyDbContext context) =>
{
    return context.Companies.ToList();
});

app.MapGet("/api/criticalthresholdtemplates", (MyDbContext context) =>
{
    return context.CriticalThresholdTemplates.ToList();
});

app.MapGet("/api/maintenances", (MyDbContext context) =>
{
    return context.Maintenances.ToList();
});

app.MapGet("/api/models", (MyDbContext context) =>
{
    return context.Models.ToList();
});

app.MapGet("/api/notificationtemplates", (MyDbContext context) =>
{
    return context.NotificationTemplates.ToList();
});

app.MapGet("/api/operators", (MyDbContext context) =>
{
    return context.Operators.ToList();
});

app.MapGet("/api/paymentmethods", (MyDbContext context) =>
{
    return context.PaymentMethods.ToList();
});

app.MapGet("/api/paymenttypes", (MyDbContext context) =>
{
    return context.PaymentTypes.ToList();
});

app.MapGet("/api/places", (MyDbContext context) =>
{
    return context.Places.ToList();
});

app.MapGet("/api/products", (MyDbContext context) =>
{
    return context.Products.ToList();
});

app.MapGet("/api/roles", (MyDbContext context) =>
{
    return context.Roles.ToList();
});

app.MapGet("/api/sales", (MyDbContext context) =>
{
    return context.Sales.ToList();
});

app.MapGet("/api/servicepriority", (MyDbContext context) =>
{
    return context.ServicePriorities.ToList();
});

app.MapGet("/api/users", (MyDbContext context) =>
{
    return context.Users.ToList();
});

app.MapGet("/api/vendingmachines", (MyDbContext context) =>
{
    return context.VendingMachines.ToList();
});

app.MapGet("/api/vendingmachinepaymenttypes", (MyDbContext context) =>
{
    return context.VendingmashinePaymenttypes.ToList();
});

app.MapGet("/api/workmodes", (MyDbContext context) =>
{
    return context.WorkModes.ToList();
});
app.Run();

