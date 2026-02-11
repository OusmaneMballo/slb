using System.Net.Mime;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.ResponseCompression;
using Newtonsoft.Json.Converters;

namespace Slb.Prism.RO.Service.AppStore.WebAPI.BuilderExtensions;

internal static class AspNetCoreExtension
{
    public static void ConfigureAspNetCore(this WebApplicationBuilder builder)
    {
        builder.Services.AddControllers(options =>
        {
            options.Filters.Add(new AuthorizeFilter());
        }).AddNewtonsoftJson(options =>
        {
            options.SerializerSettings.Converters.Add(new StringEnumConverter());
        });
        
        builder.Services.AddResponseCompression(options =>
        {
            options.Providers.Add<GzipCompressionProvider>();

            //exclude plx (zip) files 
            options.ExcludedMimeTypes = new [] { MediaTypeNames.Application.Octet };
        });
    }
    
    public static void UseAspNetCore(this WebApplication app)
    {
        app.UseResponseCompression();
        app.MapControllers();
    }
}