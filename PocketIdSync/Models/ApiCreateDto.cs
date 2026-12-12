namespace PocketIdSync.Models;

sealed partial class ApiCreateDto
{
    public required string Name { get; set; }
    public required string Resource { get; set; }
    public string? AccessTokenSigningAlg { get; set; }
    public bool? AllowCimdClients { get; set; }
}

sealed partial class ApiUpdateDto
{
    public required string Name { get; set; }
    public string? AccessTokenSigningAlg { get; set; }
    public bool? AllowCimdClients { get; set; }
}
