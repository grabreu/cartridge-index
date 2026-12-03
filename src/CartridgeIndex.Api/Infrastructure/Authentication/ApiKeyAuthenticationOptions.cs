using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authentication;

namespace CartridgeIndex.Api.Infrastructure.Authentication;

public sealed class ApiKeyAuthenticationOptions : AuthenticationSchemeOptions
{
    public const string SectionName = "Authentication:Schemes:ApiKey";

    [Required] public string Key { get; init; } = string.Empty;
}
