using Mas.Api.Core;
using Mas.Api.Core.Implementation; // added for SharedService
using Mas.Api.Core.Models;
using Mas.Common.Database.Interface;
using Mas.Common.Logging;
using Mas.Common.Logging.Extensions;
using System.Net;

namespace Mas.Api.WebApi.Middleware
{
    /// <summary>
    /// Middleware to validate machine credentials passed via headers for endpoints
    /// decorated with the <see cref="MachineCredentialAttribute"/>. If the attribute
    /// is not present on the selected endpoint, this middleware is a no-op.
    /// Expected headers:
    ///   x-mas-machine-name
    ///   x-mas-machine-password
    /// </summary>
    public class MachineCredentialMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IMasLogger<MachineCredentialMiddleware> _logger;
        private readonly IMongoDbRepository<MasWorkstationCredential> _credentialRepository;

        public MachineCredentialMiddleware(RequestDelegate next,
            IMasLogger<MachineCredentialMiddleware> logger,
            IMongoDbRepository<MasWorkstationCredential> credentialRepository)
        {
            _next = next;
            _logger = logger;
            _credentialRepository = credentialRepository;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Retrieve the selected endpoint after routing
            var endpoint = context.GetEndpoint();
            if (endpoint == null || !endpoint.Metadata.Any(m => m is MachineCredentialAttribute))
            {
                // Endpoint not marked for machine credential validation, continue
                await _next(context);
                return;
            }

            // Read headers
            var machineName = context.Request.Headers[Constants.MachineNameHeader].ToString();
            var machinePassword = context.Request.Headers[Constants.MachinePasswordHeader].ToString();

            if (string.IsNullOrWhiteSpace(machineName) || string.IsNullOrWhiteSpace(machinePassword))
            {
                _logger.LogWarning("Machine credential headers missing.");
                await WriteErrorAsync(context, HttpStatusCode.Forbidden, Constants.Forbidden);
                return;
            }

            try
            {
                // Fetch credential document
                var credential = await _credentialRepository.ReadDocumentAsync(c => c.WorkstationName == machineName);
                if (credential == null)
                {
                    _logger.LogWarning("Machine {Machine} not found.", machineName);
                    await WriteErrorAsync(context, HttpStatusCode.Unauthorized, Constants.Unauthorized);
                    return;
                }

                // Validate hashed password
                var hashed = SharedService.HashString(machinePassword);
                if (hashed == null || !hashed.Equals(credential.WorkstationMachinePasswordHash, StringComparison.InvariantCulture))
                {
                    _logger.LogWarning("Invalid credentials for machine {Machine}.", machineName);
                    await WriteErrorAsync(context, HttpStatusCode.Unauthorized, Constants.Unauthorized);
                    return;
                }

                // Store for later usage by controllers/services
                context.Items[Constants.MachineNameItemKey] = machineName;
                context.Items[Constants.MachinePasswordItemKey] = machinePassword;

                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating machine credentials.");
                await WriteErrorAsync(context, HttpStatusCode.InternalServerError, Constants.Error);
            }
        }

        private static async Task WriteErrorAsync(HttpContext context, HttpStatusCode statusCode, string message)
        {
            context.Response.StatusCode = (int)statusCode;
            context.Response.ContentType = "application/json";
            var response = new ActionResponse
            {
                Success = false,
                Message = message,
                StatusCode = (int)statusCode
            };
            await context.Response.WriteAsJsonAsync(response);
        }
    }
}
