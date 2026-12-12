using Generator.Equals;
using PocketIdSync.Models;
using PocketIdSync.Utils;

namespace PocketIdSync.ModelSpecs;

[Equatable]
sealed partial class OidcClientSpec
{
    public string? Id { get; set; }

    public string? ClientType { get; set; }

    public string? Name { get; set; }

    [CustomEquality(typeof(StringEmptyEqualityComparer))]
    public string? Notes { get; set; }

    [UnorderedEquality(System.StringComparison.OrdinalIgnoreCase)]
    public string[] CallbackURLs { get; set; } = [];

    [UnorderedEquality(System.StringComparison.OrdinalIgnoreCase)]
    public string[] LogoutCallbackURLs { get; set; } = [];

    [CustomEquality(typeof(StringEmptyEqualityComparer))]
    public string? BackchannelLogoutURL { get; set; }

    public string? LaunchURL { get; set; }

    public bool? IsPublic { get; set; }

    [CustomEquality(typeof(StringEmptyEqualityComparer))]
    public string? ClaimMappingPolicyId { get; set; }

    [CustomEquality(typeof(BooleanDefaultEqualityComparer))]
    public bool? PkceEnabled { get; set; }

    [CustomEquality(typeof(BooleanDefaultEqualityComparer))]
    public bool? PkceSupported { get; set; }

    [CustomEquality(typeof(BooleanDefaultEqualityComparer))]
    public bool? RequiresReauthentication { get; set; }

    [CustomEquality(typeof(BooleanDefaultEqualityComparer))]
    public bool? RequiresPushedAuthorizationRequests { get; set; }

    [CustomEquality(typeof(StringEmptyEqualityComparer))]
    public string? TokenSigningAlg { get; set; }

    [CustomEquality(typeof(BooleanDefaultEqualityComparer))]
    public bool? SkipConsent { get; set; }

    [CustomEquality(typeof(BooleanDefaultEqualityComparer))]
    public bool? DeviceCodeEnabled { get; set; }

    [CustomEquality(typeof(BooleanDefaultEqualityComparer))]
    public bool? Disabled { get; set; }

    public OidcClientCredentialsDto? Credentials { get; set; }

    [UnorderedEquality(System.StringComparison.OrdinalIgnoreCase)]
    public string[] AllowedGroups { get; set; } = [];

    public string? LogoPath { get; set; }

    [IgnoreEquality]
    public byte[]? LogoContent { get; set; }

    public string? LogoDarkPath { get; set; }

    [IgnoreEquality]
    public byte[]? LogoDarkContent { get; set; }

    public int? AccessTokenDurationMinutes { get; set; }

    public int? RefreshTokenDurationMinutes { get; set; }

    [UnorderedEquality]
    public ApiPermission[]? UserDelegatedPermissions { get; set; }

    [UnorderedEquality]
    public ApiPermission[]? ClientPermissions { get; set; }
}

sealed class OidcClientKind : KubernetesSpec<OidcClientSpec> { }
