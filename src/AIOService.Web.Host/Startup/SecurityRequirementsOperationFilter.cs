using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Abp.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace AIOService.Web.Host.Startup
{
    public class SecurityRequirementsOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            if (operation == null || context == null)
            {
                return;
            }

            var methodInfo = context.MethodInfo;
            if (methodInfo == null)
            {
                return;
            }

            var actionAttrs = methodInfo.GetCustomAttributes(true).ToList();
            if (actionAttrs.OfType<AbpAllowAnonymousAttribute>().Any())
            {
                return;
            }

            var controllerTypeInfo = methodInfo.DeclaringType?.GetTypeInfo();
            var controllerAttrs = controllerTypeInfo?.GetCustomAttributes(true) ?? Array.Empty<object>();
            var actionAbpAuthorizeAttrs = actionAttrs.OfType<AbpAuthorizeAttribute>().ToList();

            if (!actionAbpAuthorizeAttrs.Any() && controllerAttrs.OfType<AbpAllowAnonymousAttribute>().Any())
            {
                return;
            }

            var controllerAbpAuthorizeAttrs = controllerAttrs.OfType<AbpAuthorizeAttribute>().ToList();
            if (controllerAbpAuthorizeAttrs.Any() || actionAbpAuthorizeAttrs.Any())
            {
                if (!operation.Responses.ContainsKey("401"))
                {
                    operation.Responses.Add("401", new OpenApiResponse { Description = "Unauthorized" });
                }

                var permissions = controllerAbpAuthorizeAttrs
                    .Union(actionAbpAuthorizeAttrs)
                    .SelectMany(p => p.Permissions)
                    .Distinct()
                    .ToList();

                if (permissions.Any() && !operation.Responses.ContainsKey("403"))
                {
                    operation.Responses.Add("403", new OpenApiResponse { Description = "Forbidden" });
                }

                operation.Security ??= new List<OpenApiSecurityRequirement>();

                var scheme = new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "bearerAuth"
                    }
                };

                var requirement = new OpenApiSecurityRequirement
                {
                    [scheme] = permissions.Any() ? permissions : new List<string>()
                };

                var hasExistingRequirement = operation.Security.Any(existing =>
                    existing.Keys.Any(key => key.Reference?.Type == ReferenceType.SecurityScheme && key.Reference?.Id == scheme.Reference?.Id));

                if (!hasExistingRequirement)
                {
                    operation.Security.Add(requirement);
                }
            }
        }
    }
}
