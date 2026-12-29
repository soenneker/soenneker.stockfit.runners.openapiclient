using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.StockFit.Runners.OpenApiClient.Utils.Abstract;

public interface IFileOperationsUtil
{
    /// <summary>Generates the client in an empty output directory, or updates the client repository when no output directory is set.</summary>
    ValueTask Process(CancellationToken cancellationToken = default);
}
