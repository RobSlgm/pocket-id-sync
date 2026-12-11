using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using PocketIdSync.Models;
using RestSharp;

namespace PocketIdSync.Apis.OidcClients;

sealed class OidcClientsIdApi(PocketIdClient PocketId, string Id)
{
    public OidcClientsLogoApi Logo(LogoThemeMode theme) => new(PocketId, Id, theme);

    public async Task<ApiResult<OidcClientCompleteDto>> GetAsync(CancellationToken ct)
    {
        var request = new RestRequest("/admin/clients/{id}").AddUrlSegment("id", Id);
        var response = await PocketId.Api.ExecuteGetAsync<OidcClientCompleteDto>(request, ct);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return response.Ok<OidcClientCompleteDto>();
        }
        if (!response.IsSuccessful || response.Data is null)
        {
            return response.Nok<OidcClientCompleteDto>();
        }
        return response.Ok(response.Data);
    }

    public async Task<ApiResult<OidcClientCompleteDto>> PutAsync(OidcClientUpdateDto data, CancellationToken ct)
    {
        var request = new RestRequest("/admin/clients/{id}").AddUrlSegment("id", Id).AddBody(data);
        var response = await PocketId.Api.ExecutePutAsync<OidcClientCompleteDto>(request, ct);
        if (response.IsSuccessful)
        {
            return await GetAsync(ct);
        }
        return response.Nok<OidcClientCompleteDto>(response.Content);
    }

    public async Task<ApiResult<int>> DeleteAsync(CancellationToken ct)
    {
        var request = new RestRequest("/admin/clients/{id}").AddUrlSegment("id", Id);
        var response = await PocketId.Api.ExecuteDeleteAsync(request, ct);
        if (response.IsSuccessful)
        {
            return response.Ok(0);
        }
        return response.Nok<int>(response.Content);
    }

    public async Task<ApiResult<OidcClientCompleteDto>> PutAllowedUserGroupsAsync(UserGroupMinimalDto[] data, CancellationToken ct)
    {
        var body = new UpdateAllowedUserGroupsDto { UserGroupIds = data.Select(g => g.Id).ToArray()! };
        var request = new RestRequest("/admin/clients/{id}/allowed-user-groups").AddUrlSegment("id", Id).AddBody(body);
        var response = await PocketId.Api.ExecutePutAsync<OidcClientCompleteDto>(request, ct);
        if (response.IsSuccessful)
        {
            return response.Ok(response.Data);
        }
        return response.Nok<OidcClientCompleteDto>(response.Content);
    }

    public async Task<ApiResult<SecretDto>> SetSecretAsync(CancellationToken ct)
    {
        var request = new RestRequest("/admin/clients/{id}/secret").AddUrlSegment("id", Id);
        var response = await PocketId.Api.ExecutePostAsync<SecretDto>(request, ct);
        if (response.IsSuccessful)
        {
            return response.Ok(response.Data);
        }
        return response.Nok<SecretDto>(response.Content);
    }

    public async Task<ApiResult<ClientApiAccessDto>> GetClientAccess(CancellationToken ct)
    {
        var request = new RestRequest("/admin/api-access/{id}/apis").AddUrlSegment("id", Id);
        var response = await PocketId.Api.ExecuteGetAsync<ClientApiAccessDto[]>(request, ct);
        if (response.IsSuccessful)
        {
            // TODO: Check return value, is now an array
            return response.Ok(response.Data is null || response.Data.Length == 0 ? null : response.Data[0]);
        }
        return response.Nok<ClientApiAccessDto>();
    }

    public async Task<ApiResult<ClientApiAccessDto>> UpdateClientAccess(ClientApiAccessUpdateDto body, CancellationToken ct)
    {
        var request = new RestRequest("/admin/apis/{id}/").AddUrlSegment("id", Id).AddBody(body);
        var response = await PocketId.Api.ExecutePutAsync<ClientApiAccessDto>(request, ct);
        if (response.IsSuccessful)
        {
            return response.Ok(response.Data);
        }
        return response.Nok<ClientApiAccessDto>();
    }
}
