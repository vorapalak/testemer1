using Azure;
using Azure.Security.KeyVault.Secrets;
using Moq;

namespace Mas.Api.Tests.Fakes
{
    // A lightweight fake that mimics Azure Key Vault's SecretClient behavior for tests
    public class SecretClientFake: SecretClient
    {
        private readonly Dictionary<string, KeyVaultSecret?> _store = new(StringComparer.OrdinalIgnoreCase);
        private Exception? _exceptionToThrow;

        // Seed a secret into the fake store
        public void AddSecret(string name, string? value) => _store[name] = new KeyVaultSecret(name, value);

        // Remove a secret from the fake store
        public void RemoveSecret(string name) => _store.Remove(name);

        // Configure the fake to throw an exception on GetSecret/GetSecretAsync
        public void ThrowOnGet(Exception ex) => _exceptionToThrow = ex;

        // Reset the fake to its initial state
        public void Reset()
        {
            _store.Clear();
            _exceptionToThrow = null;
        }

        // Async version matching SecretClient signature
        public override Task<Response<KeyVaultSecret>> GetSecretAsync(string name, string? version = null, CancellationToken cancellationToken = default)
        {
            if (_exceptionToThrow is not null)
            {
                return Task.FromException<Response<KeyVaultSecret>>(_exceptionToThrow);
            }

            _store.TryGetValue(name, out var secret);
            return Task.FromResult(Response.FromValue(secret, Mock.Of<Response>()));
        }

        // Sync version for parity; some code paths might use it
        public override Response<KeyVaultSecret> GetSecret(string name, string? version = null, CancellationToken cancellationToken = default)
        {
            if (_exceptionToThrow is not null)
            {
                throw _exceptionToThrow;
            }

            _store.TryGetValue(name, out var secret);
            return Response.FromValue(secret, Mock.Of<Response>());
        }
    }
}
