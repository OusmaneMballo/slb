using Slb.Planck.Apis.OpenApi;

var builder = WebApplication.CreateBuilder(args);

var services = builder.Services;

builder.Services.AddControllers();

services
    .AddOpenApiDocument(document =>
    {
        document.DocumentName = "AppStore";
        document.Title = "AppStoreV1"; // This is the official name of the interface. It should be a string with no spaces, and follow Pascal case.
        document.Version = "1.0.0";
        document.OperationProcessors.Add(new HeaderParametersProcessor());
    });

var app = builder.Build();

app.UseOpenApi();
app.UseSwaggerUi();
app.MapControllers();

app.Run();
