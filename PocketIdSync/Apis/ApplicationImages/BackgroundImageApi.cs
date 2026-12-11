using System.Threading;
using System.Threading.Tasks;
using PocketIdSync.Sync;

namespace PocketIdSync.Apis.ApplicationImages;

sealed class BackgroundImageApi(PocketIdClient PocketId) : ApplicationImagesBase
{
    public async Task<ApiResult<byte[]>> GetAsync(CancellationToken ct) => await GetAsync(PocketId, "/application-assets/background", ct);
    public async Task<ApiResult<int>> PutAsync(ConfigStoreFile data, CancellationToken ct) => await PutAsync(PocketId, "/admin/application-assets/background", data, ct);
}
