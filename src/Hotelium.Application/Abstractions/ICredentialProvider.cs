namespace Hotelium.Application.Abstractions
{
    public sealed class ProviderCredentials
    {
        public string ClientId { get; }
        public string ClientSecret { get; }
        public string? BaseUrl { get; }
        public string? TokenUrl { get; }
        public string SourceDescription { get; }

        public ProviderCredentials(
            string clientId,
            string clientSecret,
            string? baseUrl = null,
            string? tokenUrl = null,
            string sourceDescription = "memory")
        {
            ClientId = clientId ?? string.Empty;
            ClientSecret = clientSecret ?? string.Empty;
            BaseUrl = baseUrl;
            TokenUrl = tokenUrl;
            SourceDescription = sourceDescription ?? "memory";
        }

        public bool HasClientCredentials
            => !string.IsNullOrWhiteSpace(ClientId) && !string.IsNullOrWhiteSpace(ClientSecret);
    }

    /// <summary>
    /// Supplies external provider credentials from env vars, gitignored local config, or in-memory session prompt.
    /// Never persists secrets to repo files or game saves (NFR-005).
    /// </summary>
    public interface ICredentialProvider
    {
        ProviderCredentials? GetCredentials();
        void SetSessionCredentials(ProviderCredentials? credentials);
        void ClearSessionCredentials();
    }
}
