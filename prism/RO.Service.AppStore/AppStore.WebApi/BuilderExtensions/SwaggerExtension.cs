using System.Reflection;
using Microsoft.OpenApi.Models;

namespace Slb.Prism.RO.Service.AppStore.WebAPI.BuilderExtensions;

internal static class SwaggerExtension
{
    private static string Location => Directory.GetParent(Assembly.GetExecutingAssembly().Location)?.FullName;
    private static AssemblyName AssemblyName => Assembly.GetExecutingAssembly().GetName();
    private static string ServiceVersion => $"v{AssemblyName.Version?.Major ?? 1}";
    private static string FullServiceName => AssemblyName.Name;

    public static void ConfigureSwaggerOptions(this WebApplicationBuilder builder)
    {
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
            {
                options.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
                options.SwaggerDoc(ServiceVersion, new OpenApiInfo
                {
                    Title = FullServiceName,
                    Version = ServiceVersion
                });
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme.",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "bearer"
                });
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new List<string>()
                    }
                });
                options.DescribeAllParametersInCamelCase();
                options.IncludeXmlComments(Path.Combine(Location, $"{FullServiceName}.xml"));
            }
        );
    }

    public static void UseSwaggerOptions(this WebApplication app)
    {
        app.UseSwagger(c => { c.RouteTemplate = "swagger/docs/{documentName}/swagger.json"; });
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint($"docs/{ServiceVersion}/swagger.json", $"Public API {ServiceVersion}");
        });
    }
}
