using apiweb.Application.Services;
using apiweb.Domain.Models;

var builder = WebApplication.CreateBuilder(args);

//inyeccion de dependencias
builder.Services.AddSingleton<ProductService>();
builder.Services.AddSingleton<CustomerService>();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/getProductos", (ProductService service) =>
{
    return Results.Ok(service.GetAll());
});

app.MapPost("/addProduct", (Product product,ProductService service) =>
{
    var create = service.Add(product);
    return Results.Created($"/products/{product.Id}", create);
});

app.MapPut("/editProduct/{Id:int}", (int Id, Product product, ProductService service) =>
{
    var update = service.Update(Id, product);
    return Results.Ok(update);
});

app.MapDelete("/deleteProduct/{Id:int}", (int Id, ProductService service) =>
{
    return Results.Ok(service.Delete(Id));
});

app.MapGet("/getCustomers", (CustomerService service) =>
{
    return Results.Ok(service.GetAll());
});

app.MapPost("/createCustomer", (Customer customer, CustomerService service) =>
{
    var create = service.Create(customer);
    return Results.Created($"/customers/{customer.Id}", create);
});

app.MapPut("/updateCustomer/{id:int}", (int id,Customer customer, CustomerService service) =>
{
    var update = service.Update(id, customer);
    return Results.Ok(update);
});

app.MapDelete("/deleteCustomer/{id:int}", (int id, CustomerService service) =>
{
    return Results.Ok(service.Delete(id));
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
