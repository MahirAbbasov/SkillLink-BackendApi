using Amazon.S3.Model;
using Amazon.S3;
using Amazon;

namespace Skill_Link__Final_Project_.Service
{
    public class S3Service
    {
        private readonly IAmazonS3 _amazonS3;
        private readonly string _bucketName;
        public S3Service(IConfiguration configuration)
        {
            var accessKey = configuration["AWS:AccessKey"];
            var secretKey = configuration["AWS:SecretKey"];
            var region = RegionEndpoint.GetBySystemName(configuration["AWS:Region"]);
            _bucketName = configuration["AWS:BucketName"];
            _amazonS3 = new AmazonS3Client(accessKey, secretKey, region);
        }
        public async Task<string> UploadFileAsync(IFormFile file)
        {
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            using var stream = file.OpenReadStream();

            var request = new PutObjectRequest
            {
                BucketName = _bucketName,
                Key = fileName,
                InputStream = stream,
                ContentType = file.ContentType,
            };

            await _amazonS3.PutObjectAsync(request);

            var fileUrl = $"https://{_bucketName}.s3.amazonaws.com/{fileName}";
            return fileUrl;
        }
        public async Task DeleteFileByUrlAsync(string fileUrl)
        {
            var key = GetKeyFromUrl(fileUrl);
            var request = new DeleteObjectRequest
            {
                BucketName = _bucketName,
                Key = key
            };

            await _amazonS3.DeleteObjectAsync(request);
        }

        private string GetKeyFromUrl(string url)
        {
            var uri = new Uri(url);
            return uri.AbsolutePath.TrimStart('/');
        }
    }
}
