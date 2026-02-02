
using FDR11.Sales.Rest.Modules;
using Scalar.AspNetCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Register Modules
builder.RegisterModules();

var app = builder.Build();

app.UseCors("CorsPolicy");

// Register endpoints
app.MapEndpoints();

app.MapScalarApiReference(options =>
{
    options.Title = $"{Assembly.GetExecutingAssembly().GetName().Name} API";
    options.Theme = ScalarTheme.DeepSpace;
});
app.MapOpenApi();
// Configure the HTTP request pipeline.
app.UseSwagger(s =>
{
    s.RouteTemplate = "documentation/{documentName}/documentation.json";
});
app.UseSwaggerUI(s =>
{
    s.SwaggerEndpoint("/documentation/v1/documentation.json", "FDR Sales");
    s.RoutePrefix = "documentation";
});

app.Run();