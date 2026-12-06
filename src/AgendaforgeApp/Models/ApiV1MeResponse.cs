using System;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Models;

namespace AgendaforgeApp.Models;

public record ApiV1MeResponse
{
    /// <summary>
    /// Opaque organization id.
    /// </summary>
    [JsonPropertyName("orgId")]
    public required string OrgId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Display name of the organization.
    /// </summary>
    [JsonPropertyName("orgName")]
    public required string OrgName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
