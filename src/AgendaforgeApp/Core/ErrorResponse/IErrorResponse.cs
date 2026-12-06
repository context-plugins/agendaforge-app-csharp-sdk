using System.Threading;
using System.Threading.Tasks;
using AgendaforgeApp.Core.Models;

namespace AgendaforgeApp.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
