using System.ComponentModel.DataAnnotations;

namespace Dotnet.AWSS3.Presentation.Options;

public sealed class AWSS3Settings
{
    [Required]
    public string Region { get; init; } = string.Empty;

    [Required]
    public string BucketName { get; init; } = string.Empty;

    [Required]
    public string AccessKeyId { get; init; } = string.Empty;

    [Required]
    public string AccessSecretKey { get; init; } = string.Empty;
}
