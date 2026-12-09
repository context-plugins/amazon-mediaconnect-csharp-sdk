using System.Threading;
using System.Threading.Tasks;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
