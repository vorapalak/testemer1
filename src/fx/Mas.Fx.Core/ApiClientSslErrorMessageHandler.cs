using System;
using System.Net.Http;

namespace Mas.Fx.Core
{
    /// <summary>
    /// Provides a handler for managing SSL certificate validation for API clients.
    /// </summary>
    public class ApiClientSslErrorMessageHandler
    {
        /// <summary>
        /// Creates an <see cref="HttpMessageHandler"/> that optionally allows invalid SSL certificates.
        /// </summary>
        /// <param name="allowInvalidCerts">
        /// If <c>true</c>, allows invalid SSL certificates for domains ending with "emrsn.org".
        /// For other domains, enforces normal SSL checks.
        /// If <c>false</c>, enforces normal SSL checks for all domains.
        /// </param>
        /// <returns>
        /// An <see cref="HttpMessageHandler"/> configured for SSL certificate validation.
        /// </returns>
        public HttpMessageHandler SslErrorHandler(bool allowInvalidCerts = false)
        {
            if (!allowInvalidCerts)
            {
                return new HttpClientHandler();
            }
            else
            {
                return new HttpClientHandler
                {
                    // sonar fix: S2853
                    ServerCertificateCustomValidationCallback = (httpRequestMessage, cert, cetChain, policyErrors) =>
                    {
                        var host = httpRequestMessage.RequestUri.Host;

                        // allow all emrsn.org domains regardless of certificate trust
                        if (host.EndsWith("emrsn.org", StringComparison.OrdinalIgnoreCase))
                        {
                            return true;
                        }

                        // for all other domains, enforce normal SSL checks
                        return policyErrors == System.Net.Security.SslPolicyErrors.None;
                    }
                };
            }
        }
    }
}
