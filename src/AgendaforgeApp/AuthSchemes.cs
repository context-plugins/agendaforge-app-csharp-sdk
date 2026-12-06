using AgendaforgeApp.Core;
using AgendaforgeApp.Core.Authentication;
using AgendaforgeApp.Core.Authentication.ApiKey;
using AgendaforgeApp.Core.Authentication.Bearer;

namespace AgendaforgeApp;

internal sealed class AuthSchemes
{
    public IAuthScheme BearerApiKey { get; }
    public IAuthScheme HeaderApiKey { get; }

    public AuthSchemes(AgendaforgeAppClientOptions options)
    {
        BearerApiKey =
            BearerAuthScheme.Create(
                "BearerApiKey",
                options.BearerApiKeyProvider,
                options.BearerApiKey ?? EnvironmentVariables.Get("AGENDAFORGE_APP_BEARER_API_KEY"));
        HeaderApiKey =
            ApiKeyHeaderScheme.Create(
                "HeaderApiKey",
                "X-API-Key",
                options.HeaderApiKeyProvider,
                options.HeaderApiKey ?? EnvironmentVariables.Get("AGENDAFORGE_APP_HEADER_API_KEY"));
    }
}
