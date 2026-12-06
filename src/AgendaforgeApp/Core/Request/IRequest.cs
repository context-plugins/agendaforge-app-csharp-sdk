using System.Net.Http;

namespace AgendaforgeApp.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
