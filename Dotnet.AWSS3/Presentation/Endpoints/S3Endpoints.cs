using Amazon.S3;
using Amazon.S3.Model;
using Carter;
using Dotnet.AWSS3.Presentation.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Dotnet.AWSS3.Presentation.Endpoints;

public class S3Endpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/upload", async ([FromForm] IFormFile file,
            [FromServices] IAmazonS3 s3Client,
            [FromServices] IOptions<AWSS3Settings> settings) =>
        {
            if (file is null)
                return Results.BadRequest("No file");

            Stream stream = file.OpenReadStream();

            Guid key = Guid.CreateVersion7();

            PutObjectRequest request = new()
            {
                BucketName = settings.Value.BucketName,
                Key =  $"uploads/{key}",
                ContentType = file.ContentType,
                InputStream = stream
            };

            await s3Client.PutObjectAsync(request);

            return Results.Ok(key);

        })
            .DisableAntiforgery();

        app.MapGet("/presigned/{key}", async (string key,
            [FromServices] IAmazonS3 client,
            IOptions<AWSS3Settings> settings
            ) =>
        {
            GetPreSignedUrlRequest request = new()
            {
                BucketName = settings.Value.BucketName,
                Key = $"uploads/{key}",
                Verb = HttpVerb.GET,
                Expires = DateTime.UtcNow.AddSeconds(20)

            };

            string url = await client.GetPreSignedURLAsync(request);

            return Results.Ok(url);
        });
    }
}
