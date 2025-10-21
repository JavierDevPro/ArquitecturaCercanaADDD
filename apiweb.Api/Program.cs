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

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
