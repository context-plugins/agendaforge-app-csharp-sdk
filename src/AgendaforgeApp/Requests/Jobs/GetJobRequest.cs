namespace AgendaforgeApp.Requests.Jobs;

/// <summary>
/// The inputs of the GetJob operation.
/// </summary>
public sealed record GetJobRequest
{
    /// <summary>
    /// The jobId returned by the 202 response.
    /// </summary>
    public required string Id { get; init; }
}
