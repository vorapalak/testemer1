using System;

namespace Mas.Api.WebApi.Middleware
{
    /// <summary>
    /// Marker attribute indicating that the decorated controller/action
    /// requires machine credential validation via MachineCredentialMiddleware.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public sealed class MachineCredentialAttribute : Attribute
    {
    }
}
