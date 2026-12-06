using System;
using System.Collections.Generic;
using AgendaforgeApp.Core.Authentication;
using AgendaforgeApp.Core.Configuration;
using AgendaforgeApp.Core.Hooks;
using AgendaforgeApp.Servers;

namespace AgendaforgeApp;

public class AgendaforgeAppClientOptions
{
    public ServerEnvironment Environment { get; set; } = ServerEnvironment.Default();
    public RetryOptions Retry { get; set; } = new();
    public LoggingOptions Logging { get; set; } = new();
    public TimeProvider TimeProvider { get; set; } = TimeProvider.System;
    public ServerOptions Server { get; set; } = new();
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(100);
    /// <summary>
    /// Maximum time to wait for the next frame of a streaming (SSE) response before the stream is
    /// torn down with a timeout. Bounds only the wait for the server between frames, never the
    /// caller's own processing time. Set to <c>System.Threading.Timeout.InfiniteTimeSpan</c> to wait
    /// indefinitely.
    /// </summary>
    public TimeSpan StreamReadTimeout { get; set; } = TimeSpan.FromSeconds(60);
    public IReadOnlyList<SdkHook> Hooks { get; set; } = [];
    /// <summary>
    /// Organization API key sent as "Authorization: Bearer afk_live_...". Keys are created in Settings &gt; API Tokens with named scopes (see x-api-key-scopes): public_api grants this REST API; mcp:read and mcp:write grant the AgendaForge MCP server; tickets:import grants ticket imports. Every endpoint here requires the public_api scope except POST /api/v1/imports/tickets, which requires tickets:import.
    /// </summary>
    public string? BearerApiKey { get; set; }
    public CredentialProvider<string>? BearerApiKeyProvider { get; set; }
    /// <summary>
    /// The same afk_live_ organization API key sent as an X-API-Key header instead of a Bearer token. Identical scope semantics to bearerApiKey.
    /// </summary>
    public string? HeaderApiKey { get; set; }
    public CredentialProvider<string>? HeaderApiKeyProvider { get; set; }
}
