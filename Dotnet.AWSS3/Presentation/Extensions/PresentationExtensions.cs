using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Dotnet.AWSS3.Presentation.Options;
using Microsoft.Extensions.Options;

namespace Dotnet.AWSS3.Presentation.Extensions;

public static class PresentationExtensions
{
    public static IServiceCollection AddPresentationLayer(this IServiceCollection services)
    {
        services.AddOptions<AWSS3Settings>()
            .ValidateOnStart()
            .ValidateDataAnnotations()
            .BindConfiguration("AWSS3Settings");

        services.AddSingleton<IAmazonS3>(serviceProvider =>
        {
            AWSS3Settings settings = serviceProvider.GetRequiredService<IOptions<AWSS3Settings>>().Value;

            AmazonS3Config config = new()
            {
                DefaultAWSCredentials = new BasicAWSCredentials(settings.AccessKeyId, settings.AccessSecretKey),
                RegionEndpoint = RegionEndpoint.GetBySystemName(settings.Region)
            };

            return new AmazonS3Client(config);
        });


        return services;
    }
}
