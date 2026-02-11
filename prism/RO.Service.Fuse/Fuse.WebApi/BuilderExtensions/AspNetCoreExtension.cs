using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.ResponseCompression;
using Newtonsoft.Json.Converters;

namespace Slb.Prism.RO.Service.Fuse.WebApi.BuilderExtensions;

internal static class AspNetCoreExtension
{
    public static void ConfigureAspNetCore(this WebApplicationBuilder builder)
    {
        builder.Services.AddControllers(options =>
        {
            options.Filters.Add(new AuthorizeFilter());
            options.Filters.Add(new ProblemDetailsExceptionFilter());
        }).AddNewtonsoftJson(options =>
        {
            options.SerializerSettings.Converters.Add(new StringEnumConverter());
        });
        
        builder.Services.AddResponseCompression(options =>
        {
            options.Providers.Add<GzipCompressionProvider>();
        });
    }
    
    public static void UseAspNetCore(this WebApplication app)
    {
        app.UseResponseCompression();
        app.MapControllers();
    }
}