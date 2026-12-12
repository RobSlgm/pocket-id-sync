using System;
using Generator.Equals;

namespace PocketIdSync.Models;

[Equatable]
sealed partial class ApiResponseDto
{
    public string? AccessTokenSigningAlg { get; set; }

    public bool? AllowCimdClients { get; set; }

    [IgnoreEquality]
    public DateTimeOffset? CreatedAt { get; set; }

    [IgnoreEquality]
    public string? Id { get; set; }

    public string? Name { get; set; }

    [UnorderedEquality]
    public ApiPermissionResponseDto[] Permissions { get; set; } = [];

    public string? Resource { get; set; }
}
