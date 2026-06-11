using Taz.CA_SOLID_SDD.Presentation.Handlers;
using Taz.CA_SOLID_SDD.Infrastructure;
using Taz.CA_SOLID_SDD.Application;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Swagger/OpenAPI configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddExceptionHandler<FlurlExceptionHandler>();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();

builder.Services.AddProblemDetails();

builder.Services.AddInfrastructure(builder.Configuration);
// Register Application services after Infrastructure
builder.Services.AddApplication();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "CA-SOLID-SDD API v1");
        c.RoutePrefix = string.Empty; // serve Swagger UI at app root
    });
}

app.UseAuthorization();
app.UseExceptionHandler();
app.MapControllers();

app.Run();
