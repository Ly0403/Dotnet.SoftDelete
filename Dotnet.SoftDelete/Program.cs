using Dotnet.SoftDelete.Domain.Abstracts;
using Dotnet.SoftDelete.Domain.Dtos;
using Dotnet.SoftDelete.Domain.Entities;
using Dotnet.SoftDelete.Infrastructure.Database;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/customers", async (
    IRepository<Customer> repository,
    CancellationToken cancellationToken) =>
{
    var customers = await repository.GetAllAsync(cancellationToken);
    return Results.Ok(customers);   
});

app.MapPost("/customers", async (
    [FromBody] CreateCustomerRequest request,
    IRepository<Customer> repository,
    IUnitOfWork unitOfWork,
    CancellationToken cancellationToken) =>
{
    Customer customer = new() 
    {
      Email = request.Email,
      Name = request.Name,
      Phone = request.Phone
    };

    await repository.AddAsync(customer);
    await unitOfWork.SaveChangesAsync(cancellationToken);
    return Results.Ok();
});

app.MapDelete("/customers/{id}", async (
    Guid id,
    IRepository<Customer> repository,
    IUnitOfWork unitOfWork,
    CancellationToken cancellationToken) =>
{
Customer? customer = repository.Get(x => x.Id == id);

if (customer is null)
    return Results.NotFound();

repository.Delete(customer);

await unitOfWork.SaveChangesAsync(cancellationToken);

    return Results.NoContent();
});

app.Run();