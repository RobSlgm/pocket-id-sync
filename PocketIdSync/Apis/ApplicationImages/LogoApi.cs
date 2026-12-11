using System.Threading;
using System.Threading.Tasks;
using PocketIdSync.Sync;

namespace PocketIdSync.Apis.ApplicationImages;

sealed class LogoApi(PocketIdClient PocketId, LogoThemeMode Theme) : ApplicationImagesBase
{
    public async Task<ApiResult<byte[]>> GetAsync(CancellationToken ct) => await GetAsync(PocketId, "/application-assets/logo", Theme, ct);
    public async Task<ApiResult<int>> PutAsync(ConfigStoreFile data, CancellationToken ct) => await PutAsync(PocketId, "/admin/application-assets/logo", data, Theme, ct);
}
