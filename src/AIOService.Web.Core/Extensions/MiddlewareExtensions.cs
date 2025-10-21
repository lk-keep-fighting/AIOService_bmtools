using AIOService.Utilities;
using Microsoft.AspNetCore.Builder;
using System;
namespace AIOService.Extensions
{
    public static class MiddlewareExtensions
    {
        public static IApplicationBuilder UseHttpContextMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<HttpContextMiddleware>();
        }
    }
}