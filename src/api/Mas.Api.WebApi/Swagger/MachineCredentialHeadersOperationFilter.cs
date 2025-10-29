using Mas.Api.Core;
using Mas.Api.WebApi.Middleware; // added for attribute detection
using Mas.Common.Guard;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Mas.Api.WebApi.Swagger
{
    /// <summary>
    /// Adds custom machine credential headers to swagger operations that are decorated
    /// (at the action or controller level) with <see cref="MachineCredentialAttribute"/>.
    /// </summary>
    public class MachineCredentialHeadersOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            // Determine whether the target action or its declaring controller has the marker attribute
            Verify.If.Null(operation, nameof(operation));
            Verify.If.Null(context, nameof(context));

            var hasAttribute = context.MethodInfo.GetCustomAttributes(true)
                .OfType<MachineCredentialAttribute>().Any() ||
                (context.MethodInfo.DeclaringType?.GetCustomAttributes(true)
                    .OfType<MachineCredentialAttribute>().Any() ?? false);

            if (!hasAttribute)
            {
                // Do nothing for endpoints not requiring machine credentials
                return;
            }

            operation.Parameters ??= new List<OpenApiParameter>();

            // Machine Name header
            if (!operation.Parameters.Any(p => p.Name == Constants.MachineNameHeader))
            {
                operation.Parameters.Add(new OpenApiParameter
                {
                    Name = Constants.MachineNameHeader,
                    In = ParameterLocation.Header,
                    Description = "Machine name credential (x-mas-machine-name)",
                    Required = true,
                    Schema = new OpenApiSchema { Type = "string" }
                });
            }

            // Machine Password header
            if (!operation.Parameters.Any(p => p.Name == Constants.MachinePasswordHeader))
            {
                operation.Parameters.Add(new OpenApiParameter
                {
                    Name = Constants.MachinePasswordHeader,
                    In = ParameterLocation.Header,
                    Description = "Machine password credential (x-mas-machine-password)",
                    Required = true,
                    Schema = new OpenApiSchema { Type = "string" }
                });
            }
        }
    }
}
