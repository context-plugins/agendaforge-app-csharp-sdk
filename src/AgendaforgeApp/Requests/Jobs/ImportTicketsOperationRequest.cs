using System.ComponentModel.DataAnnotations;
using AgendaforgeApp.Models;

namespace AgendaforgeApp.Requests.Jobs;

/// <summary>
/// The inputs of the ImportTickets operation.
/// </summary>
public sealed record ImportTicketsOperationRequest
{
    /// <summary>
    /// Optional key for safe retries, retained for 24 hours. Repeating the same request on the same endpoint returns the original response and sets Idempotent-Replay: true. Reusing the key on a different endpoint returns 409.
    /// </summary>
    [StringLength(255, MinimumLength = 1)]
    public string? IdempotencyKey { get; init; }

    /// <summary>
    /// A JSON object of at most 2 MB.
    /// </summary>
    public required ImportTicketsRequest Body { get; init; }
}
