using AgendaforgeApp.Core.Validation.Attributes;

namespace AgendaforgeApp.Requests.Records;

/// <summary>
/// The inputs of the ListContacts operation.
/// </summary>
public sealed record ListContactsRequest
{
    /// <summary>
    /// Page size, 1-100. Defaults to 25; values above 100 are clamped to 100.
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 25;

    /// <summary>
    /// Opaque continuation token from the previous response's nextCursor. Omit for the first page. A malformed cursor answers 400 VALIDATION_ERROR.
    /// </summary>
    public string? Cursor { get; init; }
}
