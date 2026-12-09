using System.Threading;
using System.Threading.Tasks;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
