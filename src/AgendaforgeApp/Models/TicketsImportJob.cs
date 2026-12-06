using System;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Models;
using AgendaforgeApp.Core.Validation;
using AgendaforgeApp.Core.Validation.Attributes;
using AgendaforgeApp.Models.Enums;

namespace AgendaforgeApp.Models;

/// <summary>
/// Returned by POST /api/v1/imports/tickets and by GET /api/v1/jobs/{id} for a tickets_import job.
/// </summary>
public record TicketsImportJob
{
    /// <summary>
    /// Opaque job id.
    /// </summary>
    [JsonPropertyName("jobId")]
    public required string JobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("type")]
    public string Type { get; } = "tickets_import";

    /// <summary>
    /// completed in a 200 response; pending in a 202 response. Terminal states are completed and failed; keep polling until one is reached.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusTicketsImportJob Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Tickets in the request.
    /// </summary>
    [JsonPropertyName("total")]
    public required int Total { get; init; }

    /// <summary>
    /// Poll this URL (GET, a key with tickets:import) for progress.
    /// </summary>
    [JsonPropertyName("statusUrl")]
    [Format(FormatKind.Uri)]
    public required string StatusUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("result")]
    public required ResultTicketsImportJob Result
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
